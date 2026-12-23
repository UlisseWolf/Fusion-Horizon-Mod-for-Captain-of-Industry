using ProductID = Mafi.Core.Products.ProductProto.ID;

namespace FusionHorizon;

public static partial class ModIDs {

	/// <summary>
	/// The mod's products. After 0.3.0 they are registered by Community Products
	/// (<c>CommunityProducts</c>, a required dependency in <c>manifest.json</c>) under its
	/// <c>CommunityProducts.CP_*</c> IDs, so other mods can use the same products; this mod only
	/// uses them. <see cref="Data.SharedProducts"/> checks that every one is registered before the
	/// mod registers anything that needs them.
	/// </summary>
	public static partial class Products {
		public static readonly ProductID CanduRod                = new("CommunityProducts.CP_CanduRod");
		public static readonly ProductID HeavyWater              = new("CommunityProducts.CP_HeavyWater");
		public static readonly ProductID HeavyWaterHigh          = new("CommunityProducts.CP_HeavyWaterHigh");
		public static readonly ProductID DupicRod                = new("CommunityProducts.CP_DupicRod");
		public static readonly ProductID DupicSpentFuel          = new("CommunityProducts.CP_DupicSpentFuel");
		public static readonly ProductID IndustrialIsotopes      = new("CommunityProducts.CP_IndustrialIsotopes");
		public static readonly ProductID DepletedFissionProducts = new("CommunityProducts.CP_DepletedFissionProducts");
		public static readonly ProductID PlasmaModule            = new("CommunityProducts.CP_PlasmaModule");
		public static readonly ProductID MedicalSupplies4        = new("CommunityProducts.CP_MedicalSupplies4");
		public static readonly ProductID HeavyWaterHighTritium   = new("CommunityProducts.CP_HeavyWaterHighTritium");
		public static readonly ProductID HeavyWaterSp            = new("CommunityProducts.CP_HeavyWaterSuperPressurized");
		public static readonly ProductID Deuterium               = new("CommunityProducts.CP_Deuterium");
		public static readonly ProductID Helium                  = new("CommunityProducts.CP_Helium");
		public static readonly ProductID HeliumHot               = new("CommunityProducts.CP_HeliumHigh");
		public static readonly ProductID Tritium                 = new("CommunityProducts.CP_Tritium");
		public static readonly ProductID DtFuel                  = new("CommunityProducts.CP_FusionCoreFuel");
		public static readonly ProductID PlasmaDirty             = new("CommunityProducts.CP_PlasmaDirty");
		public static readonly ProductID PlasmaRefined           = new("CommunityProducts.CP_RefinedPlasma");
		public static readonly ProductID Plasma                  = new("CommunityProducts.CP_Plasma");
	}

	/// <summary>
	/// The IDs under which this mod registered the same products up to 0.3.0. Saves made with those
	/// versions store them; <see cref="Data.LegacyProductMigration"/> loads them as the Community
	/// Products IDs. Never reuse them for anything else.
	/// </summary>
	public static class LegacyProducts {

		/// <summary>Each 0.3.0 ID with the Community Products ID that replaces it.</summary>
		public static readonly (ProductID Old, ProductID New)[] ALL = {
			(new("Product_Candu_rod"), Products.CanduRod),
			(new("Product_heavy_water"), Products.HeavyWater),
			(new("Product_heavy_water_high"), Products.HeavyWaterHigh),
			(new("Product_dupic_rod"), Products.DupicRod),
			(new("Product_dupic_spent_fuel"), Products.DupicSpentFuel),
			(new("Product_industrial_isotopes"), Products.IndustrialIsotopes),
			(new("Product_depleted_fission_products"), Products.DepletedFissionProducts),
			(new("Product_plasma_module"), Products.PlasmaModule),
			(new("Product_medical_supplies_4"), Products.MedicalSupplies4),
			(new("Product_heavy_water_high_tritium"), Products.HeavyWaterHighTritium),
			(new("Product_heavy_water_sp"), Products.HeavyWaterSp),
			(new("Product_deuterium"), Products.Deuterium),
			(new("Product_helium"), Products.Helium),
			(new("Product_helium_hot"), Products.HeliumHot),
			(new("Product_tritium"), Products.Tritium),
			(new("Product_dtfuel"), Products.DtFuel),
			(new("Product_plasmadirty"), Products.PlasmaDirty),
			(new("Product_plasmarefined"), Products.PlasmaRefined),
			(new("Product_plasma"), Products.Plasma),
		};
	}
}
