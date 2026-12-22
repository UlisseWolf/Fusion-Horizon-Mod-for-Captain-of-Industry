using System.Linq;
using Mafi;
using Mafi.Base;
using Mafi.Core.Entities.Static;
using Mafi.Core.Entities.Static.Layout;
using Mafi.Core.Factory.Machines;
using Mafi.Core.Factory.Recipes;
using Mafi.Core.Mods;
using Mafi.Core.Products;
using Mafi.Core.Prototypes;
using Mafi.Core.Research;

namespace FusionHorizon.Data;

/// <summary>
/// Registers the research nodes and inserts one of them into the vanilla tree. Runs last: a node can
/// only unlock prototypes that are already registered.
///
/// Something the node refers to can be missing, because <see cref="RecipesData"/> or
/// <see cref="ReactorData"/> skipped it or because an update removed a parent. The node is then
/// registered without it, so that the rest of the branch can still be researched.
///
/// Game member used: <c>ResearchNodeProto.AddParent</c>, public, which adds a prerequisite to a node
/// that already exists. It only asks that the prototype database is not initialized yet, which the
/// game does after every mod has registered its data.
/// Confidence: verified (the registered prototypes were compared with version 0.3.0, apart from the CANDU II node, game 0.8.9, with a
/// placeholder for the Recipes++ node).
/// </summary>
internal class ResearchData : IModData {

	public void RegisterData(ProtoRegistrator registrator) {
		add(registrator, new ResearchSpec(ModIDs.Research.CanduReactor, "Nuclear Reactor CANDU",
				"A thermal reactor that sustains a nuclear chain reaction using natural uranium fuel " +
				"rods. The CANDU nuclear reactor is moderated by heavy water, which requires a heat " +
				"exchanger to produce steam. Warning: CANDU fuel produces spent fuel, which is " +
				"radioactive and can harm the public if not stored in a specialized facility.") {
			CostMonths = 170,
			GridPosition = new Vector2i(132, 31),
			Icon = ModIDs.Products.CanduRod,
			Parents = { Ids.Research.NuclearReactor },
			Products = { ModIDs.Products.HeavyWater, ModIDs.Products.HeavyWaterHigh, ModIDs.Products.CanduRod },
			Recipes = { ModIDs.Recipes.HeavyWater, ModIDs.Recipes.CanduRod, ModIDs.Recipes.PrimarySteamGenerator },
			Machines = { ModIDs.Machines.HeatExchangerCandu },
			Reactors = { ModIDs.Machines.CanduReactorT1 },
		});

		// Same cost as vanilla Nuclear reactor II, on which CANDU II is based.
		add(registrator, new ResearchSpec(ModIDs.Research.CanduReactor2, "Nuclear Reactor CANDU II",
				"An advanced CANDU reactor, more powerful than the first one. It can also burn MOX rods and " +
				"DUPIC Rods, and it adjusts its power level automatically if computing is available.") {
			CostMonths = 192,
			GridPosition = new Vector2i(140, 34),
			Icon = ModIDs.Products.CanduRod,
			Parents = { ModIDs.Research.CanduReactor, Ids.Research.NuclearReactor2 },
			Reactors = { ModIDs.Machines.CanduReactorT2 },
		});

		add(registrator, new ResearchSpec(ModIDs.Research.DupicRod, "DUPIC Fuel Reprocessing",
				"DUPIC (Direct Use of spent PWR fuel In CANDU) mechanically reprocesses vanilla Spent Fuel " +
				"into new fuel rods without ever chemically separating out plutonium, using the existing " +
				"Nuclear Reprocessing Plant. DUPIC Rods last longer than CANDU rods but burn out faster " +
				"than MOX rods, and they let CANDU II and CANDU III reactors run directly on reprocessed " +
				"Spent Fuel. Burning a DUPIC Rod yields DUPIC Spent Fuel, which is too degraded for " +
				"further OREOX recycling and instead feeds a Fast Breeder Reactor's breeding blanket.") {
			CostMonths = 280,
			GridPosition = new Vector2i(150, 31),
			Icon = ModIDs.Products.DupicRod,
			Parents = { Ids.Research.NuclearReactor2 },
			Products = { ModIDs.Products.DupicRod, ModIDs.Products.DupicSpentFuel },
			Recipes = { ModIDs.Recipes.DupicRodReprocessing, ModIDs.Recipes.DupicSpentFuelToBlanket },
		});
		requireDupicForFastBreeder(registrator.PrototypesDb);

		add(registrator, new ResearchSpec(ModIDs.Research.FusionReactor, "Fusion Nuclear Reactor",
				"Research into nuclear fusion reactors unlocks the production chain for tritium and " +
				"deuterium, which are used as fuel in nuclear fusion reactors. It also unlocks the " +
				"production of helium, which is used as a coolant in nuclear fusion reactors.") {
			CostMonths = 650,
			GridPosition = new Vector2i(164, 50),
			Icon = ModIDs.Products.DtFuel,
			Parents = { Ids.Research.NuclearReactor3 },
			Products = {
				ModIDs.Products.Deuterium,
				ModIDs.Products.Tritium,
				ModIDs.Products.Helium,
				ModIDs.Products.HeliumHot,
				ModIDs.Products.DtFuel,
			},
			Recipes = {
				ModIDs.Recipes.Deuterium,
				ModIDs.Recipes.Tritium,
				ModIDs.Recipes.DtFuel,
				ModIDs.Recipes.PrimarySteamGeneratorHelium,
				ModIDs.Recipes.HeliumDischargedT1,
				ModIDs.Recipes.HeliumDischargedT2,
			},
			Reactors = { ModIDs.Machines.FusionReactorT1 },
		});

		add(registrator, new ResearchSpec(ModIDs.Research.CanduReactor3, "Nuclear Reactor CANDU III",
				"A further-refined CANDU reactor, more powerful than CANDU II. Its coolant comes out " +
				"enriched with dissolved tritium, so this research also unlocks the Tritium Separator, " +
				"needed to recover both tritium and reusable Super-Pressurized Heavy Water from it.") {
			CostMonths = 750,
			GridPosition = new Vector2i(172, 50),
			Icon = ModIDs.Products.HeavyWaterHighTritium,
			Parents = { ModIDs.Research.FusionReactor, ModIDs.Research.CanduReactor2 },
			Products = { ModIDs.Products.HeavyWaterHighTritium, ModIDs.Products.HeavyWaterSp },
			Recipes = { ModIDs.Recipes.TritiumSeparation, ModIDs.Recipes.PrimarySteamGeneratorSp },
			Machines = { ModIDs.Machines.TritiumSeparator },
			Reactors = { ModIDs.Machines.CanduReactorT3 },
		});

		// The ID keeps its first, misspelled name: IDs never change once released.
		add(registrator, new ResearchSpec(ModIDs.Research.PlasmaIncinerator, "Industrial Plasma",
				"This research enables the extraction of plasma from the nuclear fusion reactor, and " +
				"through purification cycles, it produces plasma that can be used in non-nuclear " +
				"industrial systems — from Incinerator II, which allows plasma to be used as fuel for " +
				"burning waste, to sealed Plasma Modules for advanced medical equipment.") {
			CostMonths = 800,
			GridPosition = new Vector2i(178, 50),
			Icon = ModIDs.Products.Plasma,
			Parents = { ModIDs.Research.FusionReactor },
			Products = { ModIDs.Products.PlasmaDirty, ModIDs.Products.PlasmaRefined, ModIDs.Products.Plasma },
			Recipes = { ModIDs.Recipes.RefinedPlasma, ModIDs.Recipes.Plasma },
			Machines = { ModIDs.Machines.IncinerationPlantT2 },
		});

		// Needs only the Fast breeder reactor, not fusion: it is a fission technology.
		add(registrator, new ResearchSpec(ModIDs.Research.IsotopeSeparation, "Isotope Separation",
				"Separates fission platinum-group metals and sealed Cs-137/Sr-90 sources out of Fission " +
				"Products, yielding stable, reusable Industrial Isotopes. Most of the processed material " +
				"remains Depleted Fission Products, still requiring radioactive waste storage, but for " +
				"somewhat less time than untreated Fission Products.") {
			CostMonths = 550,
			GridPosition = new Vector2i(185, 31),
			Icon = ModIDs.Products.IndustrialIsotopes,
			Parents = { Ids.Research.NuclearReactor3 },
			Products = { ModIDs.Products.IndustrialIsotopes, ModIDs.Products.DepletedFissionProducts },
			Recipes = { ModIDs.Recipes.IsotopeSeparation },
		});

		add(registrator, new ResearchSpec(ModIDs.Research.MedicalSupplies4, "Medical Supplies IV",
				"Combines Industrial Isotopes for nuclear medicine with Plasma Modules for advanced " +
				"plasma-based medical equipment, unlocking Medical Supplies IV — the most advanced tier " +
				"of healthcare, provided directly to Clinics.") {
			CostMonths = 900,
			GridPosition = new Vector2i(195, 40),
			Icon = ModIDs.Products.MedicalSupplies4,
			Parents = { ModIDs.Research.IsotopeSeparation, Ids.Research.MedicalSupplies3, ModIDs.Research.PlasmaIncinerator },
			Products = { ModIDs.Products.MedicalSupplies4, ModIDs.Products.PlasmaModule },
			Recipes = { ModIDs.Recipes.PlasmaModuleAssembly, ModIDs.Recipes.MedicalSupplies4Assembly },
		});

		// Cost and position make it come before vanilla Medical supplies II, which also follows
		// Sugar cane: (124, 41) is between Sugar cane (116, 41) and Medical supplies II (132, 43).
		add(registrator, new ResearchSpec(ModIDs.Research.OrganicPesticide, "Organic Pesticides",
				"Organic pesticides are pest control products derived from natural ingredients of " +
				"botanical, microbial, or mineral origin. Although they are chemical compounds, they are " +
				"derived from natural sources and tend to break down more quickly in the environment " +
				"than synthetic pesticides, making them generally less persistent and less harmful to " +
				"ecosystems and human health.") {
			CostMonths = 60,
			GridPosition = new Vector2i(124, 41),
			Icon = ModIDs.External.Pesticide,
			Parents = { Ids.Research.SugarCane, ModIDs.External.AdvancedFarming },
			Products = { ModIDs.External.Pesticide },
			Recipes = { ModIDs.Recipes.OrganicPesticide, ModIDs.Recipes.Bioethanol },
		});
	}

	/// <summary>
	/// DUPIC sits between two vanilla nodes: Nuclear reactor II, then DUPIC, then Fast breeder reactor.
	/// </summary>
	private static void requireDupicForFastBreeder(ProtosDb db) {
		if (db.TryFind(Ids.Research.NuclearReactor3, "DUPIC as a requirement of the Fast breeder reactor", out ResearchNodeProto fastBreeder)) {
			fastBreeder.AddParent(db.GetOrThrow<ResearchNodeProto>(ModIDs.Research.DupicRod));
		}
	}

	private static void add(ProtoRegistrator registrator, ResearchSpec spec) {
		ProtosDb db = registrator.PrototypesDb;
		string feature = $"a requirement of research {spec.Id.Value}";
		ResearchNodeProtoBuilder.State node = registrator.ResearchNodeProtoBuilder
			.Start(spec.Name, spec.Id, spec.CostMonths)
			.Description(spec.Description)
			.SetGridPosition(spec.GridPosition);

		foreach (ResearchNodeProto.ID parentId in spec.Parents) {
			if (db.TryFind(parentId, feature, out ResearchNodeProto parent)) {
				node.AddParents(parent);
			}
		}
		// What is missing below was already reported in the log when it was skipped.
		if (db.Exists<ProductProto>(spec.Icon)) {
			node.AddProductIcon(spec.Icon);
		}
		foreach (ProductProto.ID product in spec.Products.Where(id => db.Exists<ProductProto>(id))) {
			node.AddProductToUnlock(product);
		}
		foreach (RecipeProto.ID recipe in spec.Recipes.Where(id => db.Exists<RecipeProto>(id))) {
			node.AddRecipeToUnlock(recipe);
		}
		foreach (MachineProto.ID machine in spec.Machines.Where(id => db.Exists<MachineProto>(id))) {
			node.AddMachineToUnlock(machine);
		}
		foreach (StaticEntityProto.ID reactor in spec.Reactors.Where(id => db.Exists<LayoutEntityProto>(id))) {
			node.AddLayoutEntityToUnlock(reactor);
		}
		node.BuildAndAdd();
	}
}
