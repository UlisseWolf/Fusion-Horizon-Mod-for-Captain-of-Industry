using Mafi;
using Mafi.Core.Prototypes;

namespace FusionHorizon.Data;

/// <summary>
/// Looks up prototypes this mod does not own (base game, Recipes++) without throwing.
/// <c>ProtosDb.GetOrThrow</c> would stop the whole mod from loading when an update removes one
/// prototype; here the caller skips only the feature that needs it, and the game log says which.
/// The mod's own prototypes, registered earlier in the same load, are looked up with
/// <c>GetOrThrow</c>: a missing one is a bug of this mod.
///
/// Game member used: <c>ProtosDb.TryGetProto&lt;T&gt;(Proto.ID, out T)</c> (public API).
/// Confidence: verified against the 0.8.9 assemblies, with prototypes removed on purpose.
/// </summary>
internal static class ProtoLookup {

	/// <summary>
	/// True when the prototype exists with the expected type. Logs nothing when the ID is absent; the game
	/// itself logs a warning when the ID belongs to another type.
	/// </summary>
	public static bool Exists<T>(this ProtosDb db, Proto.ID id) where T : Proto => db.TryGetProto<T>(id, out _);

	/// <summary>Finds a prototype, or logs one warning naming what is skipped and returns false.</summary>
	public static bool TryFind<T>(this ProtosDb db, Proto.ID id, string skippedFeature, out T proto) where T : Proto {
		if (db.TryGetProto(id, out proto)) {
			return true;
		}
		WarnMissing(id.Value, skippedFeature);
		return false;
	}

	public static void WarnMissing(string missingIds, string skippedFeature) {
		Log.Warning($"{FusionHorizonMod.LOG_PREFIX} Prototype not found: {missingIds}. Skipping: {skippedFeature}. " +
			"The game or a required mod may have been updated; please report this with your game version.");
	}
}
