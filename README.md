# Fusion Horizon

A mod for [**Captain of Industry**](https://store.steampowered.com/app/1594320/Captain_of_Industry/) that unlocks nuclear fusion and a full extended nuclear tech tree — from CANDU-style heavy-water fission reactors through fuel reprocessing to a working fusion reactor, plus late-game applications in nuclear medicine.

- **Mod ID:** `Fusion_Horizon`
- **Author:** Ulisse Wolf
- **Minimum game version:** 0.8.9
- **License:** [COI-Open v1.0](LICENSE)
- **Dependencies:** `worldgen-plus-plus`, `recipes-plus-plus`, [Community Products](https://github.com/UlisseWolf/CoI_CommunityProducts) 0.2.1 or later, `procedural-research-tree` 1.1.2 or later (distributed through the in-game [Mods browser](https://coigame.com/Mods), not GitHub)

> Fusion Horizon started as a Python/CustomAssets mod and has since been fully ported to a native C# DLL mod, following the format described in [Captain-of-industry-modding](https://github.com/MaFi-Games/Captain-of-industry-modding). The legacy version is kept in [`old/`](old) for reference and save-compatibility history; all active development happens in [`src/`](src).

## Features

### Fission — the CANDU line
- **CANDU I / II / III** heavy-water nuclear reactors, chained as real in-place upgrade tiers (CANDU I → II via `SetNextTier`). CANDU I is painted green and CANDU II blue, to tell them from the vanilla reactors whose models they use.
- **CANDU III** runs its entire coolant/steam circuit on tritium-rich heavy water instead of the regular kind, requiring a **Tritium Separator** to recover both Tritium and reusable Super-Pressurized Heavy Water.
- **DUPIC fuel reprocessing** (*Direct Use of spent PWR fuel In CANDU*): mechanically reprocesses vanilla Spent Fuel into DUPIC Rods via the real-world OREOX process, without ever chemically separating plutonium. Burns only in CANDU II/III; the resulting DUPIC Spent Fuel is isotopically degraded and instead feeds a Fast Breeder Reactor's breeding blanket.
- **Isotope Separation**: an endgame-of-fission technology that separates fission platinum-group metals and sealed Cs-137/Sr-90 sources out of vanilla Fission Products, yielding reusable Industrial Isotopes and Depleted Fission Products.

### Fusion
- A working **Fusion Nuclear Reactor**, fed by a full Deuterium/Tritium/Helium/Plasma production chain, generating up to 240 MW.
- **Industrial Plasma**: purified plasma for non-nuclear industrial use — powers a plasma-fueled Incinerator II and sealed Plasma Modules.

### Nuclear medicine
- **Medical Supplies IV**, the most advanced tier of medical care, combining Industrial Isotopes (nuclear medicine — diagnostics, radiotherapy) with Plasma Modules (advanced plasma-based medical equipment). Feeds directly into the vanilla Clinic via the same dynamic `MedicalSuppliesParam` mechanism vanilla tiers I–III use.

### Products from Community Products

Heavy Water, Deuterium, Tritium, Helium, Fusion Core Fuel, Plasma, CANDU Rod, DUPIC Rod, DUPIC Spent Fuel, Industrial Isotopes, Depleted Fission Products and Medical Supplies IV are registered by [Community Products](https://github.com/UlisseWolf/CoI_CommunityProducts) under its `CommunityProducts.CP_*` IDs, so other mods can produce and use the same products. Fusion Horizon adds the healthcare values of Medical Supplies IV and the decay of Depleted Fission Products. The mod's seven pure intermediates (Heavy Water (High), Heavy Water (High, Tritium-rich), Heavy Water (Super-Pressurized), Helium (High), Plasma Dirty, Refined Plasma and Plasma Module) are registered here, under the same IDs as in 0.3.0. If your mod needs one of them, open an issue: it can move to Community Products. See [Migrating from 0.3.0](#migrating-from-030) for existing saves.

### Everything else
- New custom machines (Heat Exchanger, Tritium Separator) alongside recipes bound to several existing vanilla machines (Nuclear Reprocessing Plant, Chemical Plant II, Assembly Plant) rather than inventing redundant buildings.
- All 22 languages of the game (see [Localization](#localization)).

## Installation

1. Make sure the dependencies (`worldgen-plus-plus`, `recipes-plus-plus`, Community Products 0.2.1 or later, `procedural-research-tree` 1.1.2 or later) are installed first.
2. Grab the latest release, or build from source (see below).
3. Drop the mod folder into your Captain of Industry `Mods` directory so that `manifest.json` sits at `.../Mods/Fusion_Horizon/manifest.json`.
4. Enable **Fusion Horizon** from the in-game mod list.

## Building from source

The active mod lives in [`src/FusionHorizonDLL`](src/FusionHorizonDLL) and follows the standard [Captain-of-industry-modding](https://github.com/MaFi-Games/Captain-of-industry-modding) DLL mod layout.

```
git clone <this-repo>
cd src/FusionHorizonDLL
dotnet build -c Release
```

The build needs the game: set the `COI_ROOT` environment variable to its install folder, or `GameDir` in an `Options.user` file next to the `.csproj`. The game-independent tests need only the .NET 8 SDK, from the repository root: `dotnet run --project tests/LogicTests`.

By default the project builds straight into your local Mods folder (`%APPDATA%\Captain of Industry\Mods\Fusion_Horizon\`) via `DeployToModsFolder` in the `.csproj` — set it to `false` if you'd rather deploy manually. Some assets (custom 3D models and textures baked into `AssetBundles/`) are produced by a companion Unity project, not by `dotnet build` alone; see `Source/Data/ProductData.cs` for the ones in use. The mod uses the game's public API, with no Harmony patch; its only reflection loads the shared products of 0.3.0 saves (see [Migrating from 0.3.0](#migrating-from-030)).

## Repository layout

```
├── AGENTS.md                 — rules for coding agents and contributors
├── CHANGELOG.md
├── docs/                     — every value, its source where known, and the game code the mod relies on
├── src/
│   └── FusionHorizonDLL/     — active C# DLL mod (this is what you build/ship)
│       ├── Source/
│       │   ├── FusionHorizonMod.cs   — entry point
│       │   ├── ModIDs.*.cs           — every prototype ID
│       │   ├── Data/                 — products, machines, reactors, recipes, research
│       │   ├── Visuals/              — colours and icons of the CANDU reactors
│       │   └── Logic/                — rules that need no game assembly, tested in tests/
│       ├── Assets/           — source textures/models feeding the Unity companion project
│       │                       (excluded from the build output — not needed at runtime)
│       ├── AssetBundles/     — compiled Unity AssetBundles referenced by the mod
│       └── Translations/     — one JSON file per language (game-native format)
├── tests/
│   └── LogicTests/           — tests of Source/Logic, without the game
└── old/
    └── Fusion_Horizon/       — legacy CustomAssets/Python version, kept for reference
```

## Migrating from 0.3.0

Up to 0.3.0 this mod registered all its products itself. Now 12 of them come from Community Products; the other seven keep their IDs and need no migration.

| 0.3.0 ID | Now |
|---|---|
| `Product_heavy_water` | `CommunityProducts.CP_HeavyWater` |
| `Product_deuterium` | `CommunityProducts.CP_Deuterium` |
| `Product_helium` | `CommunityProducts.CP_Helium` |
| `Product_tritium` | `CommunityProducts.CP_Tritium` |
| `Product_dtfuel` | `CommunityProducts.CP_FusionCoreFuel` |
| `Product_plasma` | `CommunityProducts.CP_Plasma` |
| `Product_Candu_rod` | `CommunityProducts.CP_CanduRod` |
| `Product_dupic_rod` | `CommunityProducts.CP_DupicRod` |
| `Product_dupic_spent_fuel` | `CommunityProducts.CP_DupicSpentFuel` |
| `Product_industrial_isotopes` | `CommunityProducts.CP_IndustrialIsotopes` |
| `Product_depleted_fission_products` | `CommunityProducts.CP_DepletedFissionProducts` |
| `Product_medical_supplies_4` | `CommunityProducts.CP_MedicalSupplies4` |

**Back up your save before loading it with this version.**

While a save loads, the mod temporarily redirects each of these old IDs to the Community Products product, so what is already in pipes, tanks, storages, machine buffers and reactors carries over (see `Source/Data/LegacyProductMigration.cs`). The game has no supported way to rename a product, so this reaches into a private field of the prototype database; if a game update changes that field, the mod writes a warning in the game log and these 12 products are not carried over. The save is written back with the new IDs the next time it is saved.

A save made without Community Products or `procedural-research-tree` does not list them as mods of the save. If the game unticks Fusion Horizon in the save's **Mods & DLCs** screen, load them in the game session first:

1. Install Community Products 0.2.1 or later and `procedural-research-tree` 1.1.2 or later.
2. Start a new game with Fusion Horizon and its dependencies enabled, and wait until it has loaded.
3. Without closing the game, return to the main menu and load the old save. In its **Mods & DLCs** screen, check that Fusion Horizon, Community Products and `procedural-research-tree` are all ticked.
4. Save the game. The save now lists these mods and loads normally from then on.

These steps follow those of Geology & Reservoir Engineering, tested in game there; for Fusion Horizon they are not yet tested in game. Mods that referenced these old IDs should switch to the Community Products IDs.

## Localization

Translation files live under `src/FusionHorizonDLL/Translations/<lang>.json` and use the game's native mod translation format (Captain of Industry 0.8.8+, see the [official guide](https://coigame.com/Modding/Translations)): a JSON array of `["<stringId>", "<text>"]` pairs, where a proto's name and description have the IDs `<protoId>__name` and `<protoId>__desc` (e.g. `Research_Isotope_Separation__name`). English is the text written in the source code, so there is no `en.json`. The game loads only its own language names, so Portuguese is `pt_BR.json`. `python3 .github/scripts/check_translations.py` checks that no language misses a text.

| Languages | Translated by |
|---|---|
| English | the author (in the code) |
| Russian | [**Hoochie6**](https://github.com/Hoochie63) |
| Italian, French, Spanish, German, Brazilian Portuguese | up to 0.3.0 |
| Catalan, Czech, Dutch, Estonian, Hungarian, Japanese, Korean, Norwegian Bokmål, Polish, Swedish, Turkish, Ukrainian, Simplified Chinese, Traditional Chinese | **machine translated** after 0.3.0 |

After 0.3.0, three descriptions were corrected by machine in the older languages too (see the [changelog](CHANGELOG.md)). Corrections from native speakers are welcome: edit `Translations/<lang>.json`.

Pull requests follow [AGENTS.md](AGENTS.md); [docs/](docs/README.md) lists every value, with its source where it is known.

## License

This project is licensed under the **Captain of Industry Open License (COI-Open) v1.0** — see [`LICENSE`](LICENSE) for the full text, or the canonical source at [coigame.com/Legal/CoI-Open](https://coigame.com/Legal/CoI-Open).

In short: this Work may be freely used, modified, and shared within the Captain of Industry modding community — but only in connection with Captain of Industry itself, never repurposed into an unrelated project. Any modified version must remain under this same license, and credit to the original author must be preserved.

## Credits

- **Ulisse Wolf** — original CustomAssets/Python mod and DLL conversion.
- **[Hoochie6](https://github.com/Hoochie63)** — Russian translation.
- Built against the [Captain-of-industry-modding](https://github.com/MaFi-Games/Captain-of-industry-modding) template, in the style of **CoI.MetallurgyPlus**.
- This mod was developed with Claude's support under the supervision of a human operator.
