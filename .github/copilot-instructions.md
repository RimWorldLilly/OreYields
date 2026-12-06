# GitHub Copilot Instructions for Ore Yields (Continued)

## Mod overview

Ore Yields (Continued) is a RimWorld 1.7 mod that provides configurable mining-yield and material-mass multipliers. It is based on Neceros' original mod and retains the package ID used by the continued version.

- Mod name: Ore Yields (Continued)
- Package ID / Harmony ID: `Mlie.OreYields`
- Supported RimWorld version: **1.7 only**
- Required mod: Harmony, package ID `brrainz.harmony`
- License: MIT — Copyright (c) 2020 Billy Barnes

## Current features

The mod settings have two independent sections:

1. **Mining yield:** one multiplier per resource-rock ThingDef. The supported definitions are discovered from `ThingDef` entries whose `building.isResourceRock` is true.
2. **Material mass:** one multiplier per mined material ThingDef.

Both sections default to a multiplier of 1.00.

Settings controls in each section:
- Reset sets all values in the current section to 1.00.
- Increase buttons: +10% adds 0.10 and +100% adds 1.00 to every value in the current section.
- Decrease button: -10% multiplies each current value by 0.90. **There is no -100% decrease button.**
- Mining-yield slider range: 0.00–20.00.
- Material-mass slider range: 0.01–5.00.

The increase buttons add fixed values to the multipliers. Do not document them as relative multiplication of the current setting.

Normal game factors, including storyteller settings and Mining skill, still affect the final mining yield.

## Implementation map

- `SettingsInit.cs`: discovers resource-rock definitions and initializes the saved yield and mass dictionaries.
- `BuildingProperties_EffectiveMineableYield.cs`: Harmony postfix that applies the configured mining-yield multiplier to `BuildingProperties.EffectiveMineableYield`.
- `ThingDef_BaseMass.cs`: Harmony postfix that applies the configured multiplier to `ThingDef.BaseMass`.
- `StatExtension_GetStatValue.cs`: applies the configured multiplier when the requested stat is `StatDefOf.Mass`.
- `OrePatch_Harmony.cs`: installs the Harmony patches using ID `Mlie.OreYields`.
- `YieldPatchSettings.cs`: stores and draws both settings sections.
- `YieldPatchMod.cs`: registers the mod settings and obtains the installed mod version from its manifest.

Use Harmony postfixes and preserve the original game method behavior. Avoid replacing whole methods when a targeted postfix is sufficient.

## Repository layout

- `Build.bat`: required build script at the repository root.
- `About/`: RimWorld metadata, changelog, manifest and ModSync metadata.
- `1.7/Assemblies/`: game-loadable assemblies.
- `Languages/`: English, French, German and Simplified Chinese keyed translations.
- `Source/YieldPatch.slnx`: solution.
- `Source/YieldPatch/YieldPatch.csproj`: C# project.
- `Source/YieldPatch/`: C# implementation.

Do not mistake archived or legacy files under `Source/` for the active project. The active project is `Source/YieldPatch/YieldPatch.csproj`.

## Build requirements

- .NET SDK 10
- RimWorld 1.7
- Harmony 3.0 installed in the Steam Workshop location expected by `Build.bat`

Run `Build.bat` from the repository root. It builds `Source/YieldPatch/YieldPatch.csproj` in Release mode and verifies the output at `1.7/Assemblies/YieldPatch.dll`.

Keep the existing relative paths and output layout. Do not hardcode a drive letter, a user profile path, or another machine-specific absolute path. Do not remove or omit `Build.bat` when changing the source.

## Localization

Current keyed translations are provided for English, French, German and Simplified Chinese. When adding, renaming or removing a translation key, update all four language files. In particular, keep the +10% and +100% controls available in every translation.

## Contribution and verification rules

- Inspect the relevant implementation before changing documented behavior.
- Keep the About description, README, changelog, Copilot instructions and translation keys consistent with the actual code.
- Preserve the package ID, Harmony ID, settings keys and save compatibility unless the requested change requires otherwise.
- Do not add support claims for RimWorld versions other than 1.7.
- Do not change project paths, reference paths, target framework or output paths without a concrete need.
- After C# changes, run the root `Build.bat` when the environment permits. Report clearly if the build or in-game test was not run.
- Do not claim that the mod was tested in-game unless it actually was.
