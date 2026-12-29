using MachineID = Mafi.Core.Factory.Machines.MachineProto.ID;
using ProductID = Mafi.Core.Products.ProductProto.ID;
using ResNodeID = Mafi.Core.Research.ResearchNodeProto.ID;

namespace FusionHorizon;

public static partial class ModIDs {

	/// <summary>
	/// Prototypes registered by the required mods in <c>manifest.json</c> (<c>recipes-plus-plus</c>,
	/// <c>worldgen-plus-plus</c>), not by this one. They are not in the base game's <c>Ids</c>
	/// (checked in Mafi.Base 0.8.9), and those mods offer no constants to reference, so the IDs are
	/// repeated here. Always look them up through <c>Data.ProtoLookup</c>.
	/// </summary>
	public static class External {

		public static readonly ProductID Pesticide = new("Product_Pesticide");
		public static readonly ProductID RefinedLithium = new("Product_RefinedLithium");
		public static readonly MachineID BioProcessor = new("BioProcessor");

		/// <summary>Recipes++ research node "Advanced Farming" (<c>BioProcessorData.AdvancedFarmingResearchId</c>).</summary>
		public static readonly ResNodeID AdvancedFarming = new("RecipesPP_AdvancedFarming");
	}
}
