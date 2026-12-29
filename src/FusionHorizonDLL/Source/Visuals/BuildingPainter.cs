using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mafi;
using Mafi.Core.Entities;
using Mafi.Core.Prototypes;
using Mafi.Unity.Entities;
using UnityEngine;

namespace FusionHorizon.Visuals;

/// <summary>
/// Paints CANDU I and II in their own colours (<see cref="ReactorLooks"/>), so that they can be told
/// from the vanilla reactors whose models they use.
///
/// The game calls every registered <see cref="IEntityMbInitializer"/> after it creates a building's
/// model and before it shows the blueprint material (<c>MbBasedEntitiesRenderer.AddEntityOnSync</c>);
/// the blueprint code puts back the materials it found, so the paint survives construction. The mod
/// registers this class in <c>RegisterDependencies</c>: no Harmony patch and no reflection.
///
/// The material of the walls is replaced, on these buildings only, by a copy with a repainted
/// texture, made once per reactor type and shared by all its buildings. Vanilla materials and
/// textures are never changed. The copies are destroyed when the game session ends; nothing is saved.
/// The placement preview keeps the vanilla colours, because it is built without the initializers.
///
/// The first time it sees each type it also logs the state of the model's two Animators
/// (<see cref="describeAnimators"/>).
///
/// Confidence: verified for the painting of new buildings (tested in game by the maintainer, game
/// 0.8.9); probable for the paint after construction and after an upgrade (IL of Mafi.Unity 0.8.9).
/// Geology &amp; Reservoir Engineering 2.0.0 uses the same hook.
/// </summary>
public sealed class BuildingPainter : IEntityMbInitializer, IDisposable {

	/// <summary>
	/// The animated parts of the reactor models: control rods, which follow the power level, and the fuel
	/// crane, which moves once every two spent rods. <c>NuclearReactorMb.Initialize</c> looks them up by
	/// these names among the model's direct children (IL of Mafi.Unity 0.8.9).
	/// </summary>
	private static readonly string[] ANIMATED_PARTS = { "Rods", "FuelExchange" };

	/// <summary>The painted walls of each reactor type; null when they could not be made.</summary>
	private readonly Dictionary<Proto.ID, Material?> m_walls = new();

	/// <summary>Set by a failure, which would come back for every building.</summary>
	private bool m_isTurnedOff;

	public void InitIfNeeded(EntityMb entityMb) {
		if (m_isTurnedOff) {
			return;
		}
		try {
			paintIfOurs(entityMb);
		} catch (Exception e) {
			m_isTurnedOff = true;
			Log.Warning($"{FusionHorizonMod.LOG_PREFIX} Reactor colours turned off for this session: {e.GetType().Name}: {e.Message}");
		}
	}

	/// <summary>Out of line, so that a member missing from a newer game fails inside the try above.</summary>
	[MethodImpl(MethodImplOptions.NoInlining)]
	private void paintIfOurs(EntityMb entityMb) {
		// The game also passes empty models, with no entity, for buildings whose model failed.
		if (entityMb.Entity is not IEntity entity
				|| !ReactorLooks.All.TryGetValue(entity.Prototype.Id, out ReactorLooks.Look look)) {
			return;
		}

		Proto.ID id = entity.Prototype.Id;
		if (!m_walls.TryGetValue(id, out Material? walls)) {
			Log.Info($"{FusionHorizonMod.LOG_PREFIX} {id}: model {entityMb.GetType().Name}, {describeAnimators(entityMb)}");
			walls = createWalls(id, look, entityMb);
			m_walls[id] = walls;
		}
		if (walls != null) {
			replaceWalls(entityMb, walls);
		}
	}

	public void Dispose() {
		foreach (Material? walls in m_walls.Values) {
			if (walls != null) {
				UnityEngine.Object.Destroy(walls.mainTexture);
				UnityEngine.Object.Destroy(walls);
			}
		}
		m_walls.Clear();
	}

	private static Material? createWalls(Proto.ID id, ReactorLooks.Look look, EntityMb model) {
		Material? vanilla = renderersOf(model).SelectMany(x => x.sharedMaterials).FirstOrDefault(isVanillaWalls);
		if (vanilla == null) {
			Log.Warning($"{FusionHorizonMod.LOG_PREFIX} {id}: no material with texture {ReactorLooks.WALLS_TEXTURE}. It keeps the vanilla colours.");
			return null;
		}
		// The texture first: if it fails, there is no material left behind.
		Texture2D painted = TextureRepainter.Repaint(
			vanilla.mainTexture, look.WallPaint, look.Color, $"{ReactorLooks.WALLS_TEXTURE} ({id})");
		return new Material(vanilla) { name = $"{vanilla.name} ({id})", mainTexture = painted };
	}

	private static void replaceWalls(EntityMb model, Material walls) {
		foreach (Renderer renderer in renderersOf(model)) {
			Material[] materials = renderer.sharedMaterials;
			if (materials.Any(isVanillaWalls)) {
				renderer.sharedMaterials = materials.Select(x => isVanillaWalls(x) ? walls : x).ToArray();
			}
		}
	}

	private static Renderer[] renderersOf(EntityMb model) =>
		model.gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);

	private static bool isVanillaWalls(Material? material) =>
		material != null && material.mainTexture != null && material.mainTexture.name == ReactorLooks.WALLS_TEXTURE;

	/// <summary>
	/// For the report that the CANDU reactors of 0.3.0 did not move (docs/building-looks.md): tells whether
	/// the parts the game animates are there and switched on.
	/// </summary>
	private static string describeAnimators(EntityMb model) =>
		string.Join(", ", ANIMATED_PARTS.Select(part => {
			Transform child = model.transform.Find(part);
			if (child == null || !child.TryGetComponent(out Animator animator)) {
				return $"{part}: no Animator";
			}
			return $"{part}: enabled={animator.isActiveAndEnabled}, controller={animator.runtimeAnimatorController != null}, speed={animator.speed}";
		}));
}
