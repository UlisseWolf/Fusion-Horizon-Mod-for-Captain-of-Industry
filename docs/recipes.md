# Recipes

Quantities are per cycle. "Unlocked by" is the research node that gives the recipe.
See [README.md](README.md) for what the *Source* column means. All values are the
ones of version 0.3.0, except helium venting on the large smoke stack. Defined in `Source/Data/RecipesData.cs`.

A recipe that needs a product the game no longer has is skipped with a warning in the
game log; a missing machine only drops out of the list of machines
(`Source/Logic/RecipeAvailability.cs`).

## Fuel, heavy water and steam of the CANDU reactors

| Recipe ID | Inputs | Outputs | Machines and time | Unlocked by | Source |
|---|---|---|---|---|---|
| `Recipe_Candu_Rod` | 2 Yellowcake, 1 Steel | 2 CANDU Rod | Chemical plant II 15 s | Nuclear Reactor CANDU | No recorded reason |
| `Recipe_heavy_water` | 120 Water, 40 Steam (high), 15 Acid | 100 Heavy Water, 75 Sour water | Chemical plant II 30 s | Nuclear Reactor CANDU | No recorded reason |
| `Recipe_primary_steam_generator` | 192 Heavy Water (High), 192 Water | 192 Heavy Water, 192 Steam (high) | Heat Exchanger 30 s | Nuclear Reactor CANDU | No recorded reason |
| `Recipe_primary_steam_generator_sp` | 192 Heavy Water (Super-Pressurized), 192 Water | 192 Heavy Water (High), 192 Steam (super) | Heat Exchanger 30 s | Nuclear Reactor CANDU III | No recorded reason |
| `Recipe_tritium_separation` | 60 Heavy Water (High, Tritium-rich) | 12 Tritium, 60 Heavy Water (Super-Pressurized) | Tritium Separator 15 s | Nuclear Reactor CANDU III | No recorded reason |

## Reuse of vanilla Spent Fuel, in the vanilla reprocessing plant

| Recipe ID | Inputs | Outputs | Machines and time | Unlocked by | Source |
|---|---|---|---|---|---|
| `Recipe_dupic_rod_reprocessing` | 8 Spent fuel, 2 Acid | 6 DUPIC Rod, 2 Fission product | Nuclear reprocessing plant 60 s | DUPIC Fuel Reprocessing | No recorded reason |
| `Recipe_dupic_spent_fuel_to_blanket` | 1 DUPIC Spent Fuel, 1 Acid, 1 Molten glass, 1 Salt | 1 Blanket fuel, 1 Fission product | Nuclear reprocessing plant 30 s | DUPIC Fuel Reprocessing | Vanilla: same as `SpentFuelToBlanket` |

## From vanilla Fission Product to Medical Supplies IV

| Recipe ID | Inputs | Outputs | Machines and time | Unlocked by | Source |
|---|---|---|---|---|---|
| `Recipe_isotope_separation` | 20 Fission product | 2 Industrial Isotopes, 18 Depleted Fission Products | Nuclear reprocessing plant 60 s | Isotope Separation | Design: 10 % of the mass, because little of real fission products can be separated |
| `Recipe_plasma_module_assembly` | 4 Plasma, 2 Glass | 4 Plasma Module | Chemical plant II 20 s | Medical Supplies IV | No recorded reason |
| `Recipe_medical_supplies_4_assembly` | 8 Medical Supplies III, 2 Plasma Module, 2 Industrial Isotopes | 8 Medical Supplies IV | Assembly III 20 s; Assembly IV 10 s; Assembly V 10 s ×2 | Medical Supplies IV | Machines, times and the 8 in, 8 out ratio: vanilla `MedicalSupplies3Assembly`. Plasma Module and isotope quantities: no recorded reason |

## Fuel, steam and plasma of the fusion reactor

| Recipe ID | Inputs | Outputs | Machines and time | Unlocked by | Source |
|---|---|---|---|---|---|
| `Recipe_deuterium` | 20 Heavy Water | 15 Deuterium, 5 Oxygen | Electrolyzer II 15 s | Fusion Nuclear Reactor | No recorded reason |
| `Recipe_tritium` | 20 Refined Lithium (Recipes++ or WorldGen++), 15 Blanket fuel (enriched) | 19 Tritium, 15 Helium, 1 Fission product | Enrichment plant 15 s | Fusion Nuclear Reactor | No recorded reason |
| `Recipe_dtfuel` | 15 Deuterium, 15 Tritium | 30 Fusion Core Fuel | Chemical plant II 15 s | Fusion Nuclear Reactor | No recorded reason |
| `Recipe_primary_steam_generator_helium` | 192 Helium (High), 192 Water | 192 Helium, 192 Steam (super) | Heat Exchanger 30 s | Fusion Nuclear Reactor | No recorded reason |
| `Recipe_refinedplasma` | 15 Plasma Dirty | 12 Refined Plasma, 3 Fusion Core Fuel | Enrichment plant 15 s | Industrial Plasma | No recorded reason |
| `Recipe_plasma` | 12 Refined Plasma | 10 Plasma, 2 Helium | Enrichment plant 15 s | Industrial Plasma | No recorded reason |

## Incineration Plant II

| Recipe ID | Inputs | Outputs | Machines and time | Unlocked by | Source |
|---|---|---|---|---|---|
| `Recipe_plasma_trash` | 2 Plasma, 48 Waste, 6 Water | 12 Slag, 6 Steam (super), 12 Fuel gas | Incineration Plant II 20 s | Its machine (see the note) | Vanilla `IncinerationOfWaste`: waste, water, steam quantity, 2 units of fuel, time. Plasma as fuel, steam grade, slag and fuel gas: no recorded reason |
| `Recipe_plasma_trash_compact` | 2 Plasma, 16 Waste pressed, 6 Water | 12 Slag, 6 Steam (super), 12 Fuel gas | Incineration Plant II 20 s | Its machine (see the note) | Vanilla `IncinerationOfWastePressed`: as above |

## Lets the player get rid of excess helium: a recipe with no output, on the vanilla smoke stacks

| Recipe ID | Inputs | Outputs | Machines and time | Unlocked by | Source |
|---|---|---|---|---|---|
| `Helium_discharged_T2` | 30 Helium | nothing | Smoke stack (large) 30 s ×15 | Fusion Nuclear Reactor | Vanilla gases there: 300 in 20 s; up to 0.3.0 it was ×1 |
| `Helium_discharged_T1` | 30 Helium | nothing | Smoke stack 30 s | Fusion Nuclear Reactor | Vanilla gases there: 20 in 20 s |

## Unlocked by the "Organic Pesticides" research

| Recipe ID | Inputs | Outputs | Machines and time | Unlocked by | Source |
|---|---|---|---|---|---|
| `Recipe_Bioethanol` | 8 Sugar, 8 Carbon dioxide, 8 Water | 12 Ethanol, 12 Waste water | Fermentation tank 30 s | Organic Pesticides | No recorded reason |
| `Recipe_Organic_pesticide` | 4 Ethanol, 4 Biomass | 8 Pesticide (Recipes++) | Bio Processor (Recipes++) 30 s | Organic Pesticides | No recorded reason |

**Note.** The two Incineration Plant II recipes are in no research node. The game leaves
unlocked at the start what no research unlocks (`UnlockedProtosDb.filterInitialLockedProtos`),
so they are always unlocked and usable as soon as the machine can be built.
