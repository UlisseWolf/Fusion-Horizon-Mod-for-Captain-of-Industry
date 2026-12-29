using System.Collections.Generic;
using FusionHorizon.Logic;
using Mafi.Base;
using Mafi.Core.Entities.Static;
using Mafi.Core.Prototypes;

namespace FusionHorizon.Visuals;

/// <summary>
/// The colours of CANDU I and II. They use the models of the vanilla Nuclear reactor and Nuclear
/// reactor II, whose buildings have painted bands: light blue on the first, sand on the second.
/// <see cref="BuildingPainter"/> repaints the bands on the model and <see cref="BuildingIcons"/> on
/// the icon. CANDU III keeps the vanilla look, by decision of the maintainer.
///
/// The paint's values were measured on the game's own files, 0.8.9: texture Base-2048-albedo in the
/// asset bundles nuclearreactort1_62d4 and nuclearreactort2_453c, icons in layoutentity_848f. See
/// docs/building-looks.md.
/// </summary>
internal static class ReactorLooks {

	/// <summary>Main texture of the material of the buildings' walls, in both vanilla models.</summary>
	public const string WALLS_TEXTURE = "Base-2048-albedo";

	internal sealed class Look {

		public readonly StaticEntityProto.ID VanillaBuilding;
		public readonly Rgb Color;

		/// <summary>The painted bands in the model's texture and in the icon.</summary>
		public readonly PaintProfile WallPaint, IconPaint;

		public Look(StaticEntityProto.ID vanillaBuilding, Rgb color, PaintProfile wallPaint, PaintProfile iconPaint) {
			VanillaBuilding = vanillaBuilding;
			Color = color;
			WallPaint = wallPaint;
			IconPaint = iconPaint;
		}
	}

	private static readonly Rgb GREEN = new(0x46, 0x8C, 0x55);
	private static readonly Rgb BLUE = new(0x35, 0x63, 0xAA);

	/// <summary>The dome's glass, at the same place in both icons: blue, with the yellow crane behind it.</summary>
	private static readonly Ellipse ICON_DOME = new(x: 0.449, y: 0.555, radiusX: 0.166, radiusY: 0.112);

	/// <summary>The bluish pipes on the left of the Nuclear reactor's icon.</summary>
	private static readonly Ellipse ICON_PIPES = new(x: 0.07, y: 0.31, radiusX: 0.11, radiusY: 0.08);

	public static readonly IReadOnlyDictionary<Proto.ID, Look> All = new Dictionary<Proto.ID, Look> {
		[ModIDs.Machines.CanduReactorT1] = new(Ids.Buildings.NuclearReactor, GREEN,
			wallPaint: new PaintProfile(
				hueMin: 200, hueMax: 225, saturationMin: 0.08, saturationFull: 0.16,
				medianSaturation: 0.26, medianValue: 0.61),
			iconPaint: new PaintProfile(
				hueMin: 200, hueMax: 226, saturationMin: 0.10, saturationFull: 0.18,
				medianSaturation: 0.255, medianValue: 0.68, ICON_DOME, ICON_PIPES)),
		[ModIDs.Machines.CanduReactorT2] = new(Ids.Buildings.NuclearReactorT2, BLUE,
			// Starts above the orange band of the reactor pool (hue 16 to 20), which stays orange.
			wallPaint: new PaintProfile(
				hueMin: 23, hueMax: 40, saturationMin: 0.16, saturationFull: 0.21,
				medianSaturation: 0.273, medianValue: 0.647),
			// Brightness between the band in shade (0.64) and the lit one (0.73).
			iconPaint: new PaintProfile(
				hueMin: 22, hueMax: 42, saturationMin: 0.13, saturationFull: 0.20,
				medianSaturation: 0.30, medianValue: 0.70, ICON_DOME)),
	};
}
