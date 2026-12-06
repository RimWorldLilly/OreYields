# Ore Yields (Continued)

Ore Yields lets you configure the amount of material produced by mining resource rocks and the mass of the resulting materials.

This repository is the RimWorld 1.7 version of the continued mod, based on Neceros' original work and updated with permission.

## Features

- **Mining yield multipliers:** Configure the yield multiplier for every resource-rock definition recognized by RimWorld, including resource rocks added by other mods.
- **Material mass multipliers:** Configure the mass multiplier for each material produced by those resource rocks.
- **Harmony patches:** Changes are applied through Harmony postfixes instead of replacing the original game methods.
- **Per-material settings:** Each resource rock and material has its own saved multiplier.

The final mining yield is still affected by normal game factors such as the storyteller and the miner's Mining skill.

## Mod settings

Open the **Ore Yields** mod settings to configure two groups of values:

### Mining yield

Each resource rock has a slider that controls its mining-yield multiplier.

- Range: **0.00–20.00**
- Default: **1.00** (vanilla value)

### Material mass

Each mined material has a slider that controls its Mass value.

- Range: **0.01–5.00**
- Default: **1.00** (vanilla value)

### Global adjustment buttons

The buttons operate on every value in their respective section:

| Button | Effect |
| --- | --- |
| Reset | Sets all multipliers in that section to **1.00** |
| +10% | Adds **0.10** to each multiplier |
| +100% | Adds **1.00** to each multiplier |
| -10% | Multiplies each current multiplier by **0.90** |

The increase controls are +10% and +100%; they add fixed amounts to the multiplier. For example, +10% changes 1.00 to 1.10 and 2.00 to 2.10; it does not multiply the current value by 1.10. The decrease controls include **-10% only**; there is no -100% button. Values are kept within the slider's supported range.

## Compatibility

- **Supported game version: RimWorld 1.7 only**
- **Required dependency: Harmony** (package ID: `brrainz.harmony`, Harmony 3.0 for RimWorld 1.7)

Older game-version folders have been removed from this repository. Do not install this build on earlier RimWorld versions.

## Installation

**Steam Workshop:** [Ore Yields (Continued)](https://steamcommunity.com/sharedfiles/filedetails/?id=2374350066)

**Manual installation:**
1. Download or clone this repository.
2. Place the mod folder inside `RimWorld/Mods/`.
3. Make sure the mod contains the `About/` and `1.7/` folders.
4. Enable Harmony and then Ore Yields in the RimWorld mod list.

## Building from source

The repository includes a root-level `Build.bat`; use it rather than assembling a custom build command.

Requirements:
- Windows
- .NET SDK 10
- RimWorld 1.7 installed in the normal `RimWorld/Mods/OreYields` folder layout
- Harmony 3.0 installed in the Steam Workshop location checked by `Build.bat`

Run `Build.bat` from the mod root (double-clicking it is sufficient). It checks the required SDK and reference files, builds `Source/YieldPatch/YieldPatch.csproj` in Release mode, and verifies that the output exists at:

```text
1.7/Assemblies/YieldPatch.dll
```

The C# project targets `net10.0`. Do not hardcode a personal drive letter or user-specific installation path in the project or build script.

## Credits and license

- Original mod: [Ore Yields by Neceros](https://steamcommunity.com/sharedfiles/filedetails/?id=2036872981)
- Original continued workshop page: [Ore Yields (Continued)](https://steamcommunity.com/sharedfiles/filedetails/?id=2374350066)
- License: MIT — Copyright (c) 2020 Billy Barnes
