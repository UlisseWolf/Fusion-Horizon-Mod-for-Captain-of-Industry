using Mafi.Core.Entities.Static;

namespace FusionHorizon.Data;

/// <summary>
/// Icon paths of the mod's buildings, for the build menu, the research tree and blueprints.
///
/// The game looks for the icon of a building without a custom one at
/// <c>{root}/LayoutEntity/{id}.png</c> (<c>LayoutEntityProto.Gfx.Initialize</c>), and the root is
/// "TODO" for every mod (<c>Proto.Gfx.GetGeneratedIconPathRoot</c>), so the menu shows the "Coming
/// soon" picture. Each building of this mod therefore gives its own path: the icon of the vanilla
/// building whose model it uses, or, for the repainted reactors, a path that
/// <c>Visuals/BuildingIcons</c> fills with a repainted copy of that icon.
///
/// Confidence: verified (tested in game by the maintainer, game 0.8.9). Paths read from the IL of
/// Mafi.Core 0.8.9; the vanilla icons are in the game's asset bundle layoutentity_848f.
/// </summary>
internal static class BuildingIconPaths {

	/// <summary>The generated icon of a base-game building.</summary>
	public static string Vanilla(StaticEntityProto.ID vanillaBuilding) =>
		$"Assets/Unity/Generated/Icons/LayoutEntity/{vanillaBuilding.Value}.png";

	/// <summary>The path of a repainted icon. No asset bundle holds it.</summary>
	public static string Repainted(StaticEntityProto.ID building) =>
		$"Assets/FusionHorizon/BuildingIcons/{building.Value}.png";
}
