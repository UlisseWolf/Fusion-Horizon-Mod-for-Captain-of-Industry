using System;
using System.Collections.Generic;
using FusionHorizon.Data;
using Mafi;
using Mafi.Core.Entities.Static;
using Mafi.Core.Prototypes;
using Mafi.Unity;
using UnityEngine;

namespace FusionHorizon.Visuals;

/// <summary>
/// Makes the menu icons of the reactors in <see cref="ReactorLooks"/>: the vanilla icon with its paint
/// in the reactor's colour.
///
/// <c>AssetsDb.SetRuntimeOverride(path, asset)</c> registers a picture under the path the prototype
/// gives (<see cref="BuildingIconPaths.Repainted"/>). The interface builds its icons with
/// <c>GetSharedSprite</c>, which keeps the first sprite it makes for a path, so this must run before the
/// interface exists: the mod's <c>Initialize</c> does. The game keeps these pictures between sessions,
/// so they are made once. No Harmony patch and no reflection.
///
/// Confidence: verified for the icons of the first session (tested in game by the maintainer, game
/// 0.8.9); probable for keeping them in the next ones (IL of Mafi.Unity 0.8.9).
/// </summary>
internal static class BuildingIcons {

	/// <summary>One icon that fails does not stop the others.</summary>
	public static void Register(AssetsDb assetsDb) {
		foreach (KeyValuePair<Proto.ID, ReactorLooks.Look> entry in ReactorLooks.All) {
			try {
				registerOne(assetsDb, new StaticEntityProto.ID(entry.Key.Value), entry.Value);
			} catch (Exception e) {
				Log.Warning($"{FusionHorizonMod.LOG_PREFIX} {entry.Key}: icon failed: {e.GetType().Name}: {e.Message}");
			}
		}
	}

	private static void registerOne(AssetsDb assetsDb, StaticEntityProto.ID id, ReactorLooks.Look look) {
		string path = BuildingIconPaths.Repainted(id);
		string vanillaPath = BuildingIconPaths.Vanilla(look.VanillaBuilding);
		if (!assetsDb.TryGetSharedAsset(vanillaPath, out Texture2D vanilla, suppressErrors: true, doNotCache: false)
				|| vanilla == null) {
			Log.Warning($"{FusionHorizonMod.LOG_PREFIX} {id}: icon {vanillaPath} not found; the menu will show a placeholder.");
			return;
		}

		// Made in an earlier session. The vanilla icon there means that repainting failed: try again.
		if (assetsDb.TryGetRuntimeOverride(path, out UnityEngine.Object existing)
				&& existing != null && existing != vanilla) {
			return;
		}

		// The plain icon first: if repainting fails, the menu still shows the building.
		assetsDb.SetRuntimeOverride(path, vanilla);
		assetsDb.SetRuntimeOverride(path,
			TextureRepainter.Repaint(vanilla, look.IconPaint, look.Color, $"{vanilla.name} ({id})"));
	}
}
