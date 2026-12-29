# Changelog

Changes on `staging` that are not released yet are listed under *Unreleased*.
The maintainer gives the section its version number and date at release and
sets the same version in `src/FusionHorizonDLL/manifest.json`.

## Unreleased (0.4.0)

### Changed

- The mod requires `procedural-research-tree` 1.1.2 or later. For a save made without it, follow
  the steps in the README, *Migrating from 0.3.0*.
- The mod needs Captain of Industry 0.8.9 or later (`min_game_version` and
  `max_verified_game_version` in `manifest.json`). Community Products
  0.2.1, which it now requires, was checked only on 0.8.9.
- 12 products now come from
  [Community Products](https://github.com/UlisseWolf/CoI_CommunityProducts)
  0.2.1 (`CommunityProducts.CP_*`), a new required dependency, so other mods can
  use the same products: Heavy Water, Deuterium, Tritium, Helium, Fusion Core
  Fuel, Plasma, CANDU Rod, DUPIC Rod, DUPIC Spent Fuel, Industrial Isotopes,
  Depleted Fission Products and Medical Supplies IV. Names, icons, colors,
  radioactivity, belt quantity, healthcare values and decay are unchanged. The
  cargo models of the six unit products use the game's own meshes with the same
  albedo maps, a flat normal map and a matte surface, instead of this mod's
  prefabs. Saves from 0.3.0 load the 12 old product IDs as the new ones (see the
  README, *Migrating from 0.3.0*). The mod's other seven products are
  unchanged, apart from one corrected description (see *Fixed*).
- The mod's code was rewritten to follow the new `AGENTS.md`. Products, machines,
  reactors, recipes, research, costs and IDs are the same as in 0.3.0, except the
  12 product IDs above.
- When a game or Recipes++ update removes a prototype the mod uses, the mod now
  loads without the recipe, fuel or research link that needs it and writes a
  warning in the game log. Before, the whole mod failed to load.
- The slag output of Incineration Plant II is part of the machine's layout instead
  of being added by reflection. It is at the same place, and saved connections do
  not change.

### Fixed

- The Portuguese translation was never loaded, because the game looks for
  `pt_BR.json` and the file was named `pt.json`.
- Three descriptions said something different from the recipes: the Tritium
  Separator gives Super-Pressurized Heavy Water, not regular high-pressure Heavy
  Water (Tritium Separator and Heavy Water (High, Tritium-rich)), and the helium
  steam recipe makes super-pressurized steam and gives back helium, not heavy water.

### Added

- All seven buildings have an icon in the build menu instead of the "Coming soon" picture.
- CANDU I and II have their own colours, on the building and on its icon: green and blue. CANDU III
  keeps the look of the vanilla Nuclear reactor II for now.
- A line in the game log about the moving parts of CANDU I and II, to find out why they were
  reported not to move (see `docs/building-looks.md`).
- 14 machine-translated languages: Catalan, Czech, Dutch, Estonian, Hungarian,
  Japanese, Korean, Norwegian Bokmål, Polish, Swedish, Turkish, Ukrainian,
  Simplified and Traditional Chinese. The mod now covers all 22 languages of the
  game.
- For contributors: `AGENTS.md`, reference pages in `docs/`, game-independent tests
  in `tests/LogicTests`, and checks on pull requests.
