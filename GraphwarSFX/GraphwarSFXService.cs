using SoundFlow.Abstracts.Devices;
using SoundFlow.Backends.MiniAudio;
using SoundFlow.Components;
using SoundFlow.Providers;
using SoundFlow.Structs;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Channels;

namespace GraphwarSFX;

public interface IHookEvent { }
public record class ShootEvent() : IHookEvent;
public record class ExplosionEvent(int X, int Y, int Radius) : IHookEvent;
public record class SoldierDeathEvent() : IHookEvent;

public class GraphwarSFXService
{
	public static GraphwarSFXService Instance
	{
		get
		{
			field ??= new GraphwarSFXService();
			return field;
		}
	}

	private readonly Channel<IHookEvent> _eventChannel = Channel.CreateUnbounded<IHookEvent>();
	private readonly Config _config;

	private readonly MiniAudioEngine _audioEngine = new();
	private readonly AudioPlaybackDevice _playbackDevice;

	private readonly ConcurrentDictionary<string, SoundPlayer> _cachedPlayers = new();

	public GraphwarSFXService()
	{
		const string ConfigLocation = "config.json";

		// probably not a good idea to do this in the constructor, but since this is a simple hook service, it should be fine for now
		if (!File.Exists(ConfigLocation))
		{
			this._config = new();
			File.WriteAllText(ConfigLocation, JsonSerializer.Serialize(this._config, ConfigJsonContext.Default.Config));
		}
		else
		{
			this._config = JsonSerializer.Deserialize(File.ReadAllText(ConfigLocation), ConfigJsonContext.Default.Config) ?? new();
		}

		this._audioEngine.UpdateAudioDevicesInfo();
		this._playbackDevice = this._audioEngine.InitializePlaybackDevice(
			string.IsNullOrEmpty(this._config.AudioOutputDevice) ? null : this._audioEngine.PlaybackDevices.FirstOrDefault(x => x.Name == this._config.AudioOutputDevice),
			AudioFormat.Dvd);

		this._playbackDevice.MasterMixer.Volume = this._config.Volume;

		this._playbackDevice.Start();

		Task.Run(this.ConsumeEventsAsync);
	}

	private static T Pick<T>(List<Config.WeightedItem<T>> items)
	{
		double totalWeight = items.Sum(item => item.Weight);
		double randomValue = Random.Shared.NextDouble() * totalWeight;
		double cumulativeWeight = 0;

		foreach (Config.WeightedItem<T> item in items)
		{
			cumulativeWeight += item.Weight;
			if (cumulativeWeight > randomValue)
			{
				return item.Item;
			}
		}

		return default!;
	}
	private SoundPlayer GetOrCreateSoundPlayer(string filePath)
	{
		return this._cachedPlayers.GetOrAdd(filePath, path =>
		{
			StreamDataProvider dataProvider = new(this._audioEngine, File.OpenRead(path));
			SoundPlayer player = new(this._audioEngine, AudioFormat.Dvd, dataProvider);
			this._playbackDevice.MasterMixer.AddComponent(player);
			return player;
		});
	}
	private void PlaySoundRandom(List<Config.WeightedItem<string>> items)
	{
		string filePath = Pick(items);
		this.LogDebug($"Playing sound: {filePath}");
		try
		{
			SoundPlayer player = this.GetOrCreateSoundPlayer(filePath);

			player.Seek(0);
			player.Play();
		}
		catch (Exception ex)
		{
			this.Log($"Error playing sound '{filePath}': {ex}");
		}
	}

	private async Task ConsumeEventsAsync()
	{
		bool hasDiedSinceLastShot = false;
		while (await this._eventChannel.Reader.WaitToReadAsync())
		{
			while (this._eventChannel.Reader.TryRead(out IHookEvent? hookEvent))
			{
				switch (hookEvent)
				{
					case ShootEvent shootEvent:
						hasDiedSinceLastShot = false;
						this.PlaySoundRandom(this._config.ShootSounds);
						break;
					case ExplosionEvent explosionEvent:
						if (this._config.DoNotPlayHitObstacleSoundsIfHitSoldier && hasDiedSinceLastShot)
						{
							this.LogDebug("Skipping hit obstacle sound because a soldier has died since the last shot.");
							break;
						}

						int x = explosionEvent.X;
						int y = explosionEvent.Y;

						// x: 0 ~ 770, y: 0 ~ 450
						// it has slightly narrower range because the explosion may not happen exactly on the border
						if (x <= 4 || x >= 766 || y <= 4 || y >= 446)
							this.PlaySoundRandom(this._config.HitBorderSounds);
						else
							this.PlaySoundRandom(this._config.HitObstacleSounds);

						break;
					case SoldierDeathEvent soldierDeathEvent:
						hasDiedSinceLastShot = true;
						this.PlaySoundRandom(this._config.SoldierDeathSounds);
						break;
					default:
						this.Log("Unknown event type received.");
						break;
				}
			}
		}
	}

	public void Log(string message)
	{
		Console.WriteLine(message);
	}
	[Conditional("DEBUG")]
	public void LogDebug(string message)
	{
		Console.WriteLine($"[DEBUG] {message}");
	}
	public void SendEvent(IHookEvent hookEvent)
	{
		this.LogDebug($"Sending event: {hookEvent.GetType().Name}");
		SpinWait.SpinUntil(() => this._eventChannel.Writer.TryWrite(hookEvent));
	}
}
