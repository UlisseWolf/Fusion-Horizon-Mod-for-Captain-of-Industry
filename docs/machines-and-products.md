# Machines and products

## Machines

| Machine | ID | Layout and model | Source |
|---|---|---|---|
| Heat Exchanger | `Heat_exchanger_candu` | Thermal desalinator | Vanilla |
| Incineration Plant II | `Incineration_plant_T2` | Incineration plant, plus the loose output Z for slag | Vanilla; port Z: Design |
| Tritium Separator | `Tritium_separator` | Electrolyzer II, until it has its own model | Vanilla |

None has a construction cost, workers, maintenance or electricity use, unlike the vanilla
machines they are based on: an open point in AGENTS.md section 10.

Port Z is written in the machine's layout as `v~Z`, in the last row. Up to 0.3.0 it was
added by reflection after the machine was built. The game numbers ports in reading order, so
Z is still the last one (port 6) at the same tile and direction, and saved connections do
not shift. Defined in `Source/Data/MachineData.cs`.

## Products with special behaviour

Heavy Water, Deuterium, Tritium and Helium are registered by Community Products
(`CommunityProducts.CP_*` IDs), with the same names, icons, colors and storage rules as in 0.3.0:
any nuclear, fusion or cryogenics mod can make or use them. The other 15 products are
intermediates or end products of this mod's own chains, so they stay here, in
`Source/Data/ProductData.cs`, with the IDs, icons and models of 0.3.0. One of them moves to
Community Products only when another mod asks to share it.

The products below are all registered by this mod.

| Product | Value | Source |
|---|---|---|
| Medical Supplies IV | 1.25 unity, 30 % health, 1.9 % less mortality | Design: one step after vanilla I to III (unity 0.5, 0.75, 1; health 15, 20, 25 %; mortality 0.6, 1, 1.4 %). Mortality rises by 0.5 points instead of 0.4: no recorded reason |
| Depleted Fission Products | radioactivity 6; becomes Retired waste after 50 years | Radioactivity: vanilla Fission product. Years: Design, half of vanilla's 100, because caesium-137 and strontium-90 are gone |
| DUPIC Spent Fuel | radioactivity 2 | Vanilla: Spent fuel |
| Industrial Isotopes | radioactivity 2, never decays | No recorded reason; no decay: Design, it is a product to use |
