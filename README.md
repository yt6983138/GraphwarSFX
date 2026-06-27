# GraphwarSFX

A java agent that can be used to add sound effects to your Graphwar game.

> This is done purely for fun and educational purposes. Please do not use this in a way that violates the terms of service of Graphwar or any other game.
> (Which is also why I wrote this in C# and not C or C++ properly)

# Usage
1. Download the latest release from the release page
2. Extract the `GraphwarSFX.dll` and `miniaudio.dll` to the same folder as your Graphwar executable. (ex. `D:\SteamLibrary\steamapps\common\Graphwar\`)
3. Write a `config.json` file with following content:
    ```json
    {
      "HitObstacleSounds": [{ "Weight": 1, "Item": "<path to your mp3 file>" }],
      "HitBorderSounds": [{ "Weight": 1, "Item": "<path to your mp3 file>" }],
      "ShootSounds": [{ "Weight": 1, "Item": "<path to your mp3 file>" }],
      "SoldierDeathSounds": [{ "Weight": 1, "Item": "<path to your mp3 file>" }],
      "DoNotPlayHitObstacleSoundsIfHitSoldier": true,
      "AudioOutputDevice": null,
      "Volume": 1.0
    }
    ```
    > Note: The mp3 file must be 48000 Hz, 16-bit, stereo. You can use utilities like QWwinFF to convert files.

    > Note2: You can add more elements in the `*Sounds` properties with different weights, so you get random sound effect each time.
4. Launch Graphwar with the following command line argument: `-agentpath:GraphwarSFX.dll` (ex. in the executable folder, `jre1.8\bin\java.exe -agentpath:GraphwarSFX.dll -jar graphwar.jar`)
5. Get some fun with sound effects lol

# Internals
This uses java agent and AOT compilation to hook into the game and play sound effects. The code is written in C# and uses the `SoundFlow` library to play audios.

In theory it should be cross platfrom but it isn't now because I haven't figured out how to specify a custom calling convention in unmanaged delegate pointers.
