using ProductID = Mafi.Core.Products.ProductProto.ID;

namespace FusionHorizon;

public static partial class ModIDs {

	/// <summary>The products the mod uses.</summary>
	public static partial class Products {

		// Registered by Community Products (CommunityProducts, a required dependency in
		// manifest.json), so that other mods can use the same products. Data.SharedProducts checks
		// that they exist before the mod registers anything that needs them.
		public static readonly ProductID HeavyWater              = new("CommunityProducts.CP_HeavyWater");
		public static readonly ProductID Deuterium               = new("CommunityProducts.CP_Deuterium");
		public static readonly ProductID Helium                  = new("CommunityProducts.CP_Helium");
		public static readonly ProductID Tritium                 = new("CommunityProducts.CP_Tritium");
		public static readonly ProductID DtFuel                  = new("CommunityProducts.CP_FusionCoreFuel");
		public static readonly ProductID Plasma                  = new("CommunityProducts.CP_Plasma");
		public static readonly ProductID CanduRod                = new("CommunityProducts.CP_CanduRod");
		public static readonly ProductID DupicRod                = new("CommunityProducts.CP_DupicRod");
		public static readonly ProductID DupicSpentFuel          = new("CommunityProducts.CP_DupicSpentFuel");
		public static readonly ProductID IndustrialIsotopes      = new("CommunityProducts.CP_IndustrialIsotopes");
		public static readonly ProductID DepletedFissionProducts = new("CommunityProducts.CP_DepletedFissionProducts");
		public static readonly ProductID MedicalSupplies4        = new("CommunityProducts.CP_MedicalSupplies4");

		// Registered by this mod (Data.ProductData), under the same IDs as in 0.3.0 and earlier.
		// One of them moves to Community Products only when another mod asks to share it: then its
		// ID here changes and the old one is added to LegacyProducts.
		public static readonly ProductID HeavyWaterHigh          = new("Product_heavy_water_high");
		public static readonly ProductID PlasmaModule            = new("Product_plasma_module");
		public static readonly ProductID HeavyWaterHighTritium   = new("Product_heavy_water_high_tritium");
		public static readonly ProductID HeavyWaterSp            = new("Product_heavy_water_sp");
		public static readonly ProductID HeliumHot               = new("Product_helium_hot");
		public static readonly ProductID PlasmaDirty             = new("Product_plasmadirty");
		public static readonly ProductID PlasmaRefined           = new("Product_plasmarefined");
	}

	/// <summary>
	/// The IDs under which this mod registered the shared products up to 0.3.0. Saves made with
	/// those versions store them; <see cref="Data.LegacyProductMigration"/> loads them as the
	/// Community Products IDs. Never reuse them for anything else.
	/// </summary>
	public static class LegacyProducts {

		/// <summary>Each 0.3.0 ID with the Community Products ID that replaces it.</summary>
		public static readonly (ProductID Old, ProductID New)[] ALL = {
			(new("Product_heavy_water"), Products.HeavyWater),
			(new("Product_deuterium"), Products.Deuterium),
			(new("Product_helium"), Products.Helium),
			(new("Product_tritium"), Products.Tritium),
			(new("Product_dtfuel"), Products.DtFuel),
			(new("Product_plasma"), Products.Plasma),
			(new("Product_Candu_rod"), Products.CanduRod),
			(new("Product_dupic_rod"), Products.DupicRod),
			(new("Product_dupic_spent_fuel"), Products.DupicSpentFuel),
			(new("Product_industrial_isotopes"), Products.IndustrialIsotopes),
			(new("Product_depleted_fission_products"), Products.DepletedFissionProducts),
			(new("Product_medical_supplies_4"), Products.MedicalSupplies4),
		};
	}
}
