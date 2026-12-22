# Game members the mod relies on

The mod uses only public members: no Harmony patch and no reflection.

| Member (game 0.8.9) | Used by | Confidence |
|---|---|---|
| `ProtosDb.TryGetProto`, `GetOrThrow`, `Add` | all data classes | verified |
| `MachineProtoBuilder`, `RecipeProtoBuilder`, `RecipeBindingBuilder.BindTo`, `ResearchNodeProtoBuilder` | `MachineData`, `RecipesData`, `ResearchData` | verified |
| `NuclearReactorProto` constructor, `StaticEntityProto.SetNextTier` | `ReactorData` | verified |
| `IEntityLayoutParser.ParseLayoutOrThrow`, `CustomLayoutToken` | `MachineData`, `ReactorLayouts` | verified |
| `ResearchNodeProto.AddParent` (asks that the node is not initialized yet) | `ResearchData` | verified |
| `Proto.AddParam` with `MedicalSuppliesParam`, `RadioactiveWasteParam` | `ProductData` | registration verified; what the Clinic and the Radioactive Waste Storage do with them: probable |

"Verified" means that a throwaway program registered the base game's prototypes and then the
mod's with the real assemblies (Mafi 0.8.9), and compared them field by field with those of
version 0.3.0. It does not replace a test in the game.
