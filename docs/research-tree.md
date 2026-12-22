# Research tree

Costs are in months, as `ResearchNodeProtoBuilder.Start(costMonths)` takes them; the
position is the one on the research screen. No reason was recorded for the costs, except
where a note says so. Defined in `Source/Data/ResearchData.cs`.

| Node | ID | Requires | Cost | Position |
|---|---|---|---|---|
| Nuclear Reactor CANDU | `Research_Candu_Reactor` | Nuclear reactor (vanilla) | 170 | 132, 31 |
| Nuclear Reactor CANDU II | `Research_Candu_Reactor_2` | Nuclear Reactor CANDU, Nuclear reactor II (vanilla) | 192 | 140, 34 |
| DUPIC Fuel Reprocessing | `Research_Dupic_Rod` | Nuclear reactor II (vanilla) | 280 | 150, 31 |
| Fusion Nuclear Reactor | `Research_Fusion_Reactor` | Fast breeder reactor (vanilla) | 650 | 164, 50 |
| Nuclear Reactor CANDU III | `Research_Candu_Reactor_3` | Fusion Nuclear Reactor, Nuclear Reactor CANDU II | 750 | 172, 50 |
| Industrial Plasma | `Research_Plasma_Inceneritor` | Fusion Nuclear Reactor | 800 | 178, 50 |
| Isotope Separation | `Research_Isotope_Separation` | Fast breeder reactor (vanilla) | 550 | 185, 31 |
| Medical Supplies IV | `Research_Medical_Supplies_4` | Isotope Separation, Medical supplies III (vanilla), Industrial Plasma | 900 | 195, 40 |
| Organic Pesticides | `Research_Organic_Pesticide` | Sugar cane (vanilla), Advanced Farming (Recipes++) | 60 | 124, 41 |

- **Nuclear Reactor CANDU II** costs the same as vanilla Nuclear reactor II, on which the reactor
  is based.
- **DUPIC Fuel Reprocessing** is also added as a requirement of the vanilla Fast breeder
  reactor, with the public method `ResearchNodeProto.AddParent`: Nuclear reactor II, then
  DUPIC, then Fast breeder reactor. It does not require CANDU II, the first reactor that burns
  DUPIC Rods: that would force the CANDU line on every player who wants the Fast breeder reactor.
- **Isotope Separation** needs only the Fast breeder reactor, because it is a fission
  technology.
- **Organic Pesticides** is cheap and placed between Sugar cane and Medical supplies II so
  that it comes first in practice.
- A parent or unlock that does not exist is left out with a warning in the game log, and the
  node is still registered.
