# Machines and products

## Machines

| Machine | ID | Layout and model | Build cost | Workers | Maintenance per month | Electricity | Source |
|---|---|---|---|---|---|---|---|
| Heat Exchanger | `Heat_exchanger_candu` | Thermal desalinator | 30 Construction parts III, 30 Steel | 4 | 2 (Maintenance I) | 400 kW | Vanilla: Thermal desalinator |
| Incineration Plant II | `Incineration_plant_T2` | Incineration plant, plus the loose output Z for slag | 180 Construction parts III | 16 | 8 (Maintenance I) | 500 kW | Vanilla: Incineration plant; port Z: Design |
| Tritium Separator | `Tritium_separator` | Electrolyzer II, until it has its own model | 60 Construction parts IV | 3 | 2 (Maintenance II) | 1100 kW | Vanilla: Electrolyzer II |

Up to 0.3.0 all three were free to build and run. In older saves the ones already built start to
need workers, maintenance and electricity.

Port Z is written in the machine's layout as `v~Z`, in the last row. Up to 0.3.0 it was
added by reflection after the machine was built. The game numbers ports in reading order, so
Z is still the last one (port 6) at the same tile and direction, and saved connections do
not shift. Defined in `Source/Data/MachineData.cs`.

## Products with special behaviour

Defined in `Source/Data/ProductData.cs`.

| Product | Value | Source |
|---|---|---|
| Medical Supplies IV | 1.25 unity, 30 % health, 1.9 % less mortality | Design: one step after vanilla I to III (unity 0.5, 0.75, 1; health 15, 20, 25 %; mortality 0.6, 1, 1.4 %). Mortality rises by 0.5 points instead of 0.4: no recorded reason |
| Depleted Fission Products | radioactivity 6; becomes Retired waste after 50 years | Radioactivity: vanilla Fission product. Years: Design, half of vanilla's 100, because caesium-137 and strontium-90 are gone |
| DUPIC Spent Fuel | radioactivity 2 | Vanilla: Spent fuel |
| Industrial Isotopes | radioactivity 2, never decays | No recorded reason; no decay: Design, it is a product to use |
