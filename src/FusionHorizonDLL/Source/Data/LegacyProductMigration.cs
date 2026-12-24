using System.Collections.Generic;
using System.Reflection;
using Mafi;
using Mafi.Collections;
using Mafi.Core.Products;
using Mafi.Core.Prototypes;

namespace FusionHorizon.Data;

/// <summary>
/// Lets saves made with version 0.3.0 and earlier, when this mod registered Heavy Water,
/// Deuterium, Tritium and Helium under its own IDs (<c>Product_heavy_water</c> and so on), load with
/// the Community Products products that replaced them (<see cref="ModIDs.LegacyProducts"/>). The mod's
/// other products keep their IDs and need no migration.
///
/// A save stores every prototype reference (pipe, tank and storage contents, machine and reactor
/// buffers, the product slim-ID table, unlocked protos, and so on) as the prototype's string ID, and
/// the game resolves each one with <c>ProtosDb.TryGetProto</c> while reading the save. An ID that
/// resolves to nothing becomes a "phantom" placeholder, which would silently empty every pipe, tank
/// and buffer that held these products. The game offers a supported migration hook only for recipes
/// (<c>ProtoRegistrator.RegisterRecipeMigration</c>), not for products.
///
/// So, while a save loads, this class adds each old ID as an extra key in the database's private ID
/// lookup table (<c>ProtosDb.m_protoById</c>), pointing at the Community Products prototype. The
/// aliases are added in <c>IMod.RegisterDependencies</c>, which the game calls after every mod's
/// prototypes are registered and before it reads the save's world state, and removed in
/// <c>IMod.Initialize</c>, after the save has been fully read. The per-type tables that drive every
/// listing (UI, research, slim-ID assignment) are separate and never see the aliases, so each product
/// appears once. A save loaded this way is written back with the new IDs the next time it is saved.
///
/// This is the same mechanism as <c>LegacyNaturalGasMigration</c> of Geology &amp; Reservoir
/// Engineering, by the same author, tested in game there. It relies on a private field, so it may
/// need updating after a game update: the field is checked first, and if it is missing or changed
/// the migration logs a warning and does nothing, rather than failing the load. This is the mod's
/// only reflection.
///
/// Game member used: <c>ProtosDb.m_protoById</c>, private field of type
/// <c>Dict&lt;Proto.ID, Proto&gt;</c> (read by reflection from Mafi.Core 0.8.9).
/// Confidence: probable. The alias resolves the old IDs to the new products in a test against the
/// real 0.8.9 assemblies (see the pull request); a 0.3.0 save loaded in game is not yet tested.
/// Not yet tested in game.
/// </summary>
internal static class LegacyProductMigration {

	/// <summary>Private ID lookup table of <c>ProtosDb</c> (IL, Mafi.Core 0.8.9).</summary>
	private const string PROTO_BY_ID_FIELD = "m_protoById";

	private const string FEATURE = "loading products from saves made with Fusion Horizon 0.3.0 or earlier";

	private static Dict<Proto.ID, Proto>? s_aliasedTable;
	private static readonly List<Proto.ID> s_addedAliases = new();

	public static void BeginLoad(ProtosDb protosDb) {
		EndLoad();

		if (!tryGetIdTable(protosDb, out Dict<Proto.ID, Proto> table)) {
			return;
		}

		foreach ((ProductProto.ID oldId, ProductProto.ID newId) in ModIDs.LegacyProducts.ALL) {
			if (protosDb.TryGetProto(oldId, out Proto _)) {
				// Something registers the old ID again; leave it alone.
				continue;
			}
			if (!protosDb.TryGetProto(newId, out ProductProto product)) {
				ProtoLookup.WarnMissing(newId.Value, $"{FEATURE}: '{oldId.Value}'");
				continue;
			}
			if (table.TryAdd(oldId, product)) {
				s_addedAliases.Add(oldId);
			}
		}

		if (s_addedAliases.Count > 0) {
			s_aliasedTable = table;
			Log.Info($"{FusionHorizonMod.LOG_PREFIX} Loading {s_addedAliases.Count} products of Fusion Horizon 0.3.0 " +
				"from this save as the Community Products products.");
		}
	}

	public static void EndLoad() {
		if (s_aliasedTable != null) {
			foreach (Proto.ID alias in s_addedAliases) {
				s_aliasedTable.Remove(alias);
			}
		}
		s_addedAliases.Clear();
		s_aliasedTable = null;
	}

	/// <summary>Reads the private table after checking that the field still has the expected type.</summary>
	private static bool tryGetIdTable(ProtosDb protosDb, out Dict<Proto.ID, Proto> table) {
		table = null!;
		FieldInfo? field = typeof(ProtosDb).GetField(PROTO_BY_ID_FIELD,
			BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
		if (field == null || field.FieldType != typeof(Dict<Proto.ID, Proto>)) {
			Log.Warning($"{FusionHorizonMod.LOG_PREFIX} ProtosDb.{PROTO_BY_ID_FIELD} not found or changed " +
				$"(expected {typeof(Dict<Proto.ID, Proto>).FullName}). Skipping: {FEATURE}.");
			return false;
		}
		if (field.GetValue(protosDb) is not Dict<Proto.ID, Proto> value) {
			Log.Warning($"{FusionHorizonMod.LOG_PREFIX} ProtosDb.{PROTO_BY_ID_FIELD} is empty. Skipping: {FEATURE}.");
			return false;
		}
		table = value;
		return true;
	}
}
