# Game members the mod relies on

The mod uses no Harmony patch. Its only reflection is `ProtosDb.m_protoById`, below. The members used
for colours and icons are in [building-looks.md](building-looks.md).

| Member (game 0.8.9) | Used by | Confidence |
|---|---|---|
| `ProtosDb.TryGetProto`, `GetOrThrow`, `Add` | all data classes | verified |
| `MachineProtoBuilder`, `RecipeProtoBuilder`, `RecipeBindingBuilder.BindTo`, `ResearchNodeProtoBuilder` | `MachineData`, `RecipesData`, `ResearchData` | verified |
| `NuclearReactorProto` constructor, `StaticEntityProto.SetNextTier` | `ReactorData` | verified |
| `IEntityLayoutParser.ParseLayoutOrThrow`, `CustomLayoutToken` | `MachineData`, `ReactorLayouts` | verified |
| `ResearchNodeProto.AddParent` (asks that the node is not initialized yet) | `ResearchData` | verified |
| `Proto.AddParam` with `MedicalSuppliesParam`, `RadioactiveWasteParam`, on the Community Products prototypes | `ProductData` | registration verified; what the Clinic and the Radioactive Waste Storage do with them: probable |
| `ProtosDb.m_protoById` (private field, `Dict<Proto.ID, Proto>`), one key added for each of the 12 shared products' 0.3.0 IDs while a save loads and removed after | `LegacyProductMigration` | probable: field checked on 0.8.9, aliases tested against the real assemblies; no 0.3.0 save loaded in game yet |

"Verified" means that a throwaway program registered the base game's prototypes and then the
mod's with the real assemblies (Mafi 0.8.9), and compared them field by field with those of
version 0.3.0. It does not replace a test in the game, and it loaded no save. It was run
before the products were split between this mod and Community Products, and not again since.

Recipes++ and WorldGen++ were not part of that comparison: the four prototypes in
`ModIDs.External` were placeholders with the same IDs, made for the test. How
`Recipe_tritium`, `Recipe_Organic_pesticide` and the Organic Pesticides research work with
the real ones is unchanged from 0.3.0, but was not verified.
