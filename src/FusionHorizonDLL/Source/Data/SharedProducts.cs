using System.Linq;
using Mafi.Core.Products;
using Mafi.Core.Prototypes;

namespace FusionHorizon.Data;

/// <summary>
/// Checks that Community Products registered the products this mod takes from it: Heavy Water,
/// Deuterium, Tritium and Helium (<see cref="ModIDs.LegacyProducts"/>). Community Products is a
/// required dependency, so the game loads it first and refuses to start without it; this check
/// covers an older Community Products that lacks some of them. The reactors and most recipes of the
/// mod need these products, so when one is missing the mod registers nothing and logs one warning
/// naming them, instead of stopping the game's load with an exception.
///
/// Game member used: <c>ProtosDb.TryGetProto&lt;T&gt;(Proto.ID, out T)</c> (public API, through
/// <see cref="ProtoLookup"/>).
/// Confidence: probable (the lookup was verified against the 0.8.9 assemblies when all the mod's
/// products were shared).
/// </summary>
internal static class SharedProducts {

	/// <summary>The Community Products version that registers all of them (<c>manifest.json</c>).</summary>
	internal const string MIN_COMMUNITY_PRODUCTS_VERSION = "0.2.1";

	public static bool AllRegistered(ProtosDb db) {
		string[] missing = ModIDs.LegacyProducts.ALL
			.Select(ids => ids.New)
			.Where(id => !db.Exists<ProductProto>(id))
			.Select(id => id.Value)
			.ToArray();
		if (missing.Length == 0) {
			return true;
		}
		ProtoLookup.WarnMissing(string.Join(", ", missing),
			$"every machine, recipe and research node of the mod (Community Products {MIN_COMMUNITY_PRODUCTS_VERSION} or newer is needed)");
		return false;
	}
}
