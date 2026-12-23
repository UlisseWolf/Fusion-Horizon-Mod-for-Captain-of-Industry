using Mafi;
using Mafi.Base;
using Mafi.Core.Buildings.Storages.NuclearWaste;
using Mafi.Core.Mods;
using Mafi.Core.Population;
using Mafi.Core.Products;
using Mafi.Core.Prototypes;

namespace FusionHorizon.Data;

/// <summary>
/// Gives two of the mod's products the game rules that make them work in this mod. The products
/// themselves (names, icons, cargo models, colors, radioactivity) are registered by Community
/// Products since 0.4.0 (<see cref="ModIDs.Products"/>); up to 0.3.0 this class registered them
/// under the IDs in <see cref="ModIDs.LegacyProducts"/>.
///
/// Two game systems find products by a parameter attached to them, not by a fixed list:
///  - the Clinic (<c>HospitalProto</c>) accepts every product that has a
///    <see cref="MedicalSuppliesParam"/>;
///  - the Radioactive Waste Storage turns a product with a <see cref="RadioactiveWasteParam"/> into
///    another one after some years. It stores any storable product with radioactivity above zero.
///
/// Community Products registers only the shared products, and leaves rules like these to the mods
/// that use them, so this mod adds both parameters to the Community Products prototypes, with the
/// same values as in 0.3.0.
/// Confidence: verified (the products and both parameters were compared with version 0.3.0, game
/// 0.8.9, see the pull request).
/// </summary>
internal class ProductData : IModData {

	/// <summary>Half of vanilla Fission Product's 100 years: the caesium and strontium are gone.</summary>
	private const int DEPLETED_FISSION_PRODUCTS_YEARS_TO_DECAY = 50;

	public void RegisterData(ProtoRegistrator registrator) {
		ProtosDb db = registrator.PrototypesDb;
		addDecayOfDepletedFissionProducts(db);
		addHealthcareOfMedicalSupplies4(db);
	}

	private static void addDecayOfDepletedFissionProducts(ProtosDb db) {
		if (db.TryFind(Ids.Products.RetiredWaste, "decay of Depleted Fission Products", out ProductProto retiredWaste)) {
			db.GetOrThrow<ProductProto>(ModIDs.Products.DepletedFissionProducts)
				.AddParam(new RadioactiveWasteParam(DEPLETED_FISSION_PRODUCTS_YEARS_TO_DECAY, retiredWaste.Id));
		}
	}

	/// <summary>
	/// One step after vanilla Medical supplies I to III (Mafi.Base 0.8.9): unity 0.5, 0.75, 1;
	/// health 15 %, 20 %, 25 %; mortality 0.6 %, 1 %, 1.4 %. Unity and health continue the vanilla
	/// steps; mortality rises by 0.5 instead of 0.4 points.
	/// </summary>
	private static void addHealthcareOfMedicalSupplies4(ProtosDb db) {
		db.GetOrThrow<ProductProto>(ModIDs.Products.MedicalSupplies4)
			.AddParam(new MedicalSuppliesParam(1.25.Upoints(), 30.Percent(), 1.9.Percent()));
	}
}
