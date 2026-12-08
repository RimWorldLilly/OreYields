# Ore Yields (Lilly Edition)

Ore Yields lets you configure the amount of material produced by mining resource rocks and the mass of the resulting materials.

This repository contains the RimWorld 1.7 Lilly Edition, based on **Neceros'** original mod and the continued work distributed by **Mlie**.

- Original mod: [Ore Yields by Neceros](https://steamcommunity.com/sharedfiles/filedetails/?id=2036872981)
- Continued Workshop page: [Ore Yields (Continued)](https://steamcommunity.com/sharedfiles/filedetails/?id=2374350066)
- Current mod version: **1.7.2**

## Features

- **Mining yield multipliers:** Configure the yield multiplier for every resource-rock definition recognized by RimWorld, including resource rocks added by other mods.
- **Material mass multipliers:** Configure the mass multiplier for each material produced by those resource rocks.
- **Harmony patches:** Changes are applied through Harmony postfixes instead of replacing the original game methods.
- **Per-material settings:** Each resource rock and material has its own saved multiplier.
- **Direct numeric input:** Enter a multiplier in the numeric field to the right of each slider.

The final mining yield is still affected by normal game factors such as the storyteller and the miner's Mining skill.

## Mod settings

Open the **Ore Yields** mod settings to configure two groups of values.

### Mining yield

Each resource rock has a slider and a numeric input field to its right.

- Range: **0.00–100.00**
- Default: **1.00** (vanilla value)

### Material mass

Each mined material has a slider and a numeric input field to its right.

- Range: **0.01–100.00**
- Default: **1.00** (vanilla value)

The slider and numeric field control the same value. Values entered directly are clamped to the same minimum and maximum as the slider.

### Global adjustment buttons

The buttons operate on every value in their respective section:

| Button | Effect |
| --- | --- |
| Reset | Sets all multipliers in that section to **1.00** |
| +10% | Adds **0.10** to each multiplier |
| +100% | Adds **1.00** to each multiplier |
| -10% | Multiplies each current multiplier by **0.90** |
| -100% | Sets mining-yield multipliers to **0.00** and material-mass multipliers to their minimum **0.01** |

The increase controls are +10% and +100%; they add fixed amounts to the multiplier. For example, +10% changes 1.00 to 1.10 and 2.00 to 2.10; it does not multiply the current value by 1.10. The -10% button multiplies the current value by 0.90. The -100% button reduces values to zero; material mass is clamped to its minimum of 0.01 because its allowed range does not include zero. Slider and numeric-field input both enforce the ranges listed above.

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
4. Enable Harmony and **Ore Yields (Lilly Edition)** in the RimWorld mod list.

This edition uses the package ID `lilly.oreyields`. It is a separately packaged edition; it does not share the package ID used by other distributions of Ore Yields. Avoid enabling multiple editions simultaneously unless separate mod identities are intended.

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

## 한국어 안내

Ore Yields는 채굴 가능한 광맥의 산출량 배율과 채굴된 재료의 무게 배율을 각각 설정하는 모드입니다. RimWorld 1.7 전용이며 Harmony 3.0이 필요합니다.

### 설정 방법

모드 설정에서 광맥별 산출량과 재료별 무게를 조절할 수 있습니다.

- **채굴 산출량 배율:** 0.00배부터 **100.00배**까지 설정할 수 있습니다. 기본값은 1.00배입니다.
- **재료 무게 배율:** 0.01배부터 **100.00배**까지 설정할 수 있습니다. 기본값은 1.00배입니다.
- 각 항목은 슬라이더로 조절하거나 **슬라이더 오른쪽 숫자 입력칸에 값을 직접 입력**할 수 있습니다. 직접 입력한 값도 해당 항목의 최소·최대 범위로 제한됩니다.
- **초기화:** 해당 영역의 모든 배율을 1.00으로 되돌립니다.
- **+10%:** 모든 배율에 0.10을 더합니다.
- **+100%:** 모든 배율에 1.00을 더합니다.
- **-10%:** 현재 배율에 0.90을 곱합니다.
- **-100%:** 채굴 산출량 배율은 0.00으로, 재료 무게 배율은 최소값인 0.01로 설정합니다. 무게 배율은 0이 허용되지 않아 최소값으로 제한됩니다.

증가 버튼은 현재 값에 일정량을 더하는 방식입니다. 예를 들어 2.00배에서 +10%를 누르면 2.10배가 됩니다. 산출량과 재료 무게 모두 최대 100배까지 설정할 수 있습니다.

최종 채굴 산출량은 이야기꾼 설정과 림의 채굴 기술 등 기본 게임 요소에도 영향을 받습니다.

## Credits and license

- Original mod: **Neceros** — Ore Yields.
- Continued work: **Mlie**.
- Lilly Edition: independently packaged and maintained in this repository by Lilly.
- License: MIT. See [LICENSE.md](LICENSE.md) for the retained copyright and license notices.

When redistributing this mod or substantial portions of its source, retain all applicable copyright and license notices from the original and continued work.
