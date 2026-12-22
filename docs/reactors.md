# Reactors

All four are the game's own `NuclearReactorProto`, with the layout, 3D model and
construction cost of a vanilla reactor. In the main loop and in the emergency cooling loop
they carry heavy water or helium instead of water; the Heat Exchanger makes the steam.
Defined in `Source/Data/ReactorData.cs` and `ReactorLayouts.cs`. Not yet tested in game
since the rewrite after 0.3.0; apart from the texts, the registered reactors are identical to
0.3.0.

| Value | CANDU I | CANDU II | CANDU III | Fusion | Source |
|---|---|---|---|---|---|
| ID | `Candu_Reactor_T1_build` | `Candu_Reactor_T2_Build` | `Candu_Reactor_T3_build` | `Fusion_Reactor_t1` | |
| Based on (layout, model, cost) | Nuclear reactor | Nuclear reactor II | Nuclear reactor II | Fast breeder reactor | Vanilla |
| Upgrade to | CANDU II | CANDU III | | | Same system as Nuclear reactor to Nuclear reactor II |
| Power levels | 3 | 4 | 4 | 4 | Vanilla; CANDU III: Design, see below |
| Main loop per level, every 10 s | 16 | 16 | 16 | 16 | Vanilla |
| Loop in, out | Heavy Water, Heavy Water (High) | same | Heavy Water, Heavy Water (High, Tritium-rich) | Helium, Helium (High) | Design |
| Fuel store | 40 | 40 | 80 | 160 | Vanilla; CANDU III: no recorded reason |
| Minimum fuel to run | 16 | 16 | 32 | 80 | Vanilla; CANDU III: no recorded reason |
| Computing | 0 | 12 TFlops | 24 TFlops | 18 TFlops | Vanilla; CANDU III: no recorded reason |
| On meltdown | leaks radiation | leaks radiation | leaks radiation | loses its fuel | Vanilla |

**CANDU III** is stronger than CANDU II with the same power level and quantities. The
vanilla Fast breeder reactor does the same: it doubles Nuclear reactor II's power because it
puts out a more valuable fluid. Its heat balance therefore stays the one of CANDU II.

**CANDU II** is unlocked by its own research, Nuclear Reactor CANDU II (see
[research-tree.md](research-tree.md)). Up to 0.3.0 it was in no research node, so the game
left it unlocked from the start.

## Fuels

| Fuel | Burned in | Becomes | Seconds per unit | Source |
|---|---|---|---|---|
| Uranium rod | CANDU I, II, III | Spent fuel | 120 | Vanilla |
| MOX rod | CANDU II, III | Spent MOX | 120 | Vanilla |
| CANDU Rod | CANDU I, II, III | Spent fuel | 60 | Design: natural uranium, not enriched |
| DUPIC Rod | CANDU II, III | DUPIC Spent Fuel | 80 | Design: fuel that has already burned once; see the note |
| Fusion Core Fuel | Fusion | Helium | 15 | Vanilla: core fuel of the Fast breeder reactor |

A DUPIC Rod lasts longer than a CANDU Rod and less than a MOX rod. Real DUPIC fuel also gives
more energy per tonne than the natural uranium CANDU reactors usually burn.

## Plasma from the fusion reactor

The vanilla Fast breeder reactor turns Blanket fuel into Enriched blanket fuel while it runs
("enrichment"). The fusion reactor uses the same system, with the same numbers, to turn
Fusion Core Fuel (port Q) into Plasma Dirty (port E).
