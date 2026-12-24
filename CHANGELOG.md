# Changelog

Changes on `staging` that are not released yet are listed under *Unreleased*.
The maintainer gives the section its version number and date at release and
sets the same version in `src/FusionHorizonDLL/manifest.json`.

## Unreleased (0.4.0)

### Changed

- The mod needs Captain of Industry 0.8.9 or later (`min_game_version` and
  `max_verified_game_version` in `manifest.json`). It is built and its
  prototypes are checked against the 0.8.9 assemblies, and Community Products
  0.2.1, which it now requires, was checked only on 0.8.9.
- Heavy Water, Deuterium, Tritium and Helium now come from
  [Community Products](https://github.com/UlisseWolf/CoI_CommunityProducts)
  0.2.1 (`CommunityProducts.CP_*`), a new required dependency, so other mods can
  use the same products. Names, icons, colors and storage rules are unchanged.
  Saves from 0.3.0 load the four old product IDs as the new ones (see the
  README, *Migrating from 0.3.0*). The mod's other 15 products are unchanged.
- The mod's code was rewritten to follow the new `AGENTS.md`. Products, machines,
  reactors, recipes, research, costs and IDs are the same as in 0.3.0, except the
  four product IDs above.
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

- 14 machine-translated languages: Catalan, Czech, Dutch, Estonian, Hungarian,
  Japanese, Korean, Norwegian Bokmål, Polish, Swedish, Turkish, Ukrainian,
  Simplified and Traditional Chinese. The mod now covers all 22 languages of the
  game.
- For contributors: `AGENTS.md`, reference pages in `docs/`, game-independent tests
  in `tests/LogicTests`, and checks on pull requests.
