using Mafi;
using Mafi.Base;
using Mafi.Core.Factory.Machines;
using Mafi.Core.Mods;
using Mafi.Core.Prototypes;

namespace FusionHorizon.Data;

/// <summary>
/// Registers the three machines of the mod. Each reuses the layout and the 3D model of a base-game
/// machine (read from the IL of Mafi.Base), and none of its recipes: see <see cref="RecipesData"/>.
/// The nuclear reactors are in <see cref="ReactorData"/>.
///
/// How to read a layout: <c>[N]</c> is a tile N high; <c>A@&gt;</c> is port A, where <c>@</c> is a
/// pipe, <c>#</c> a flat conveyor and <c>~</c> a loose material conveyor, and the arrow
/// points the way the product moves. The game numbers ports in reading order, top row first: a new
/// port must come after all the existing ones, or connections in saved games would shift.
///
/// Construction cost, workers, maintenance and electricity are also those of the vanilla machine each
/// one is based on.
/// Confidence: verified (the registered prototypes were compared with the vanilla ones, game 0.8.9).
/// </summary>
internal class MachineData : IModData {

	public void RegisterData(ProtoRegistrator registrator) {
		registerHeatExchanger(registrator);
		registerIncinerationPlantT2(registrator);
		registerTritiumSeparator(registrator);
	}

	/// <summary>Layout, model, costs and electricity of the vanilla Thermal desalinator.</summary>
	private static void registerHeatExchanger(ProtoRegistrator registrator) {
		addMachine(registrator, ModIDs.Machines.HeatExchangerCandu, "Heat Exchanger",
			"A heat exchanger is a device that transfers thermal energy between two fluids while " +
			"keeping them separate, allowing a circuit to be heated or cooled without mixing the " +
			"substances involved.",
			Ids.ToolbarCategories.Water,
			Costs.Machines.ThermalDesalinator,
			400.Kw(),
			"Assets/Base/Machines/Water/ThermalDesalinator.prefab",
			"A@>[3][3][3][3][3][3][3][3][3][3][3]>@W",
			"   [3][3][3][3][3][3][3][4][3][3][3]   ",
			"   [4][4][4][4][4][4][4][4][4][4][3]>@X",
			"B@>[3][3][3][3][3][3][3][3][3][3][3]   ");
	}

	/// <summary>
	/// Layout, model, costs and electricity of the vanilla Incineration plant, plus the loose output Z in the last row,
	/// for slag.
	/// </summary>
	private static void registerIncinerationPlantT2(ProtoRegistrator registrator) {
		addMachine(registrator, ModIDs.Machines.IncinerationPlantT2, "Incineration Plant II",
			"It incinerates waste with far greater efficiency than a traditional burner and " +
			"incinerator. The process has a positive energy balance and produces steam. Thanks to " +
			"the plasma, no pollution is generated, only slag from inorganic waste.",
			Ids.ToolbarCategories.Waste_Solid,
			Costs.Machines.IncinerationPlant,
			500.Kw(),
			"Assets/Base/Machines/Waste/IncinerationPlant.prefab",
			"   [2][2][2][5][5][5][8][8][8][8][8][8][8][6]   ",
			"C@>[2][2][2][5][5][5][8][8][8][8][8][8][8][6]>@Y",
			"   [2][2][2][5][5][5][8][8][8][8][8][8][8][6]   ",
			"   [2][7][7][7][7][7][8][8][8][8][8][8][8][6]   ",
			"A#>[2][7][7][7][7][7][8][8][8][8][8][8][8][6]   ",
			"B~>[2][7][7][7][7][7][8][8][8][8][8][8][8][6]   ",
			"   [2][7][7][7][7][7][8][8][8][8][8][8][8][6]   ",
			"D@>[2][2][2][3][3][3][8][8][8][8][8][8][8][6]>@X",
			"                           v~Z                  ");
	}

	/// <summary>Layout, model, costs and electricity of the vanilla Electrolyzer II, until it has its own model.</summary>
	private static void registerTritiumSeparator(ProtoRegistrator registrator) {
		addMachine(registrator, ModIDs.Machines.TritiumSeparator, "Tritium Separator",
			"Separates the tritium-rich, high-pressure heavy water drawn from a CANDU 3 reactor's " +
			"coolant loop into pure Tritium and Super-Pressurized Heavy Water, ready to be reused.",
			Ids.ToolbarCategories.Power_Nuclear,
			Costs.Machines.ElectrolyzerT2,
			1100.Kw(),
			"Assets/Base/Machines/Water/ElectrolyzerT2.prefab",
			"   [3][3][3][3][3][3][3][3]   ",
			"   [3][3][3][3][3][3][3][3]>@X",
			"A@>[3][3][3][3][3][3][3][3]   ",
			"   [3][3][3][3][3][3][3][3]>@Y",
			"   [3][3][3][3][3][3][3][3]   ");
	}

	private static void addMachine(
			ProtoRegistrator registrator, MachineProto.ID id, string name, string description,
			Proto.ID category, EntityCostsTpl costs, Electricity electricity,
			string prefabPath, params string[] layout) {
		registrator.MachineProtoBuilder
			.Start(name, id)
			.Description(description)
			.SetCost(costs)
			.SetElectricityConsumption(electricity)
			.SetCategories(category)
			.SetLayout(layout)
			.SetPrefabPath(prefabPath)
			.BuildAndAdd();
	}
}
