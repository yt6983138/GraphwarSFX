using System.Text.Json.Serialization;

namespace GraphwarSFX;

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(Config))]
public partial class ConfigJsonContext : JsonSerializerContext { }

public class Config
{
	public record struct WeightedItem<T>(T Item, double Weight);

	public List<WeightedItem<string>> HitObstacleSounds { get; set; } = [];
	public List<WeightedItem<string>> HitBorderSounds { get; set; } = [];
	public List<WeightedItem<string>> ShootSounds { get; set; } = [];
	public List<WeightedItem<string>> SoldierDeathSounds { get; set; } = [];

	public bool DoNotPlayHitObstacleSoundsIfHitSoldier { get; set; } = true;

	public string? AudioOutputDevice { get; set; } = null;
	public float Volume { get; set; } = 1.0f;
}
