# Changelog

Changes on `staging` that are not released yet are listed under *Unreleased*.
The maintainer gives the section its version number and date at release and
sets the same version in `src/FusionHorizonDLL/manifest.json`.

## Unreleased

### Changed

- **Heat Exchanger, Incineration Plant II and Tritium Separator are no longer free.**
  They have the construction cost, workers, maintenance and electricity of the vanilla
  machine each is based on: Thermal desalinator (400 kW), Incineration plant (500 kW) and
  Electrolyzer II (1100 kW). In existing saves, the ones already built start to need
  workers, maintenance and electricity, and demolishing them should give parts back.
- CANDU II has its own research, Nuclear Reactor CANDU II, after Nuclear Reactor CANDU
  and the vanilla Nuclear reactor II. Before, it could be built from the start of a new
  game. Saves where it is already unlocked keep it.
- The large smoke stack vents helium 15 times faster, like the vanilla gases.
- The mod is now marked as not safely removable from a saved game: a save with its
  buildings does not load without it.
- CANDU III also requires the CANDU II research.
- The mod's code was rewritten to follow the new `AGENTS.md`. Apart from the changes
  listed here, products, machines, reactors, recipes, research, costs and IDs are the
  same as in 0.3.0.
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
- The DUPIC research said these rods burn out faster than CANDU rods. They last longer
  than CANDU rods and less than MOX rods.
- The CANDU II and III descriptions said that the automatic power level needs rated
  power. It needs computing.

### Added

- 14 machine-translated languages: Catalan, Czech, Dutch, Estonian, Hungarian,
  Japanese, Korean, Norwegian Bokmål, Polish, Swedish, Turkish, Ukrainian,
  Simplified and Traditional Chinese. The mod now covers all 22 languages of the
  game.
- For contributors: `AGENTS.md`, reference pages in `docs/`, game-independent tests
  in `tests/LogicTests`, and checks on pull requests.
