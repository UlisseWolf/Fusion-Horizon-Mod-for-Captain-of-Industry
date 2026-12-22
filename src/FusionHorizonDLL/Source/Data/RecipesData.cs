using System.Linq;
using FusionHorizon.Logic;
using Mafi;
using Mafi.Base;
using Mafi.Core.Factory.Machines;
using Mafi.Core.Factory.Recipes;
using Mafi.Core.Mods;
using Mafi.Core.Products;
using Mafi.Core.Prototypes;

namespace FusionHorizon.Data;

/// <summary>
/// Registers every recipe, on the mod's machines and on base-game ones. Quantities are per cycle and
/// machine times are in seconds; where each value comes from is written in <c>docs/recipes.md</c>.
///
/// The letters are ports of the machine's layout. The layout symbol alone does not tell what a port
/// accepts in every machine: before giving a letter, look at the recipes that machine already has.
///
/// A recipe that needs a prototype the game no longer has is skipped with a warning, by the rules in
/// <see cref="RecipeAvailability"/>.
/// Confidence: verified (the registered prototypes were compared with version 0.3.0, apart from the helium rate, game 0.8.9, with
/// placeholders for the prototypes in <c>ModIDs.External</c>).
/// </summary>
internal class RecipesData : IModData {

	public void RegisterData(ProtoRegistrator registrator) {
		registerHeavyWaterRecipes(registrator);
		registerDupicRecipes(registrator);
		registerMedicineRecipes(registrator);
		registerFusionRecipes(registrator);
		registerPlasmaIncinerationRecipes(registrator);
		registerHeliumVenting(registrator);
		registerFarmingRecipes(registrator);
	}

	/// <summary>Fuel, heavy water and steam of the CANDU reactors.</summary>
	private static void registerHeavyWaterRecipes(ProtoRegistrator registrator) {
		add(registrator, new RecipeSpec(ModIDs.Recipes.CanduRod,
				"An industrial process that compresses yellowcake into a ceramic material and inserts it " +
				"into a steel cladding, forming a ready-to-use CANDU fuel rod.") {
			Inputs = { { Ids.Products.Yellowcake, 2, "E" }, { Ids.Products.Steel, 1, "D" } },
			Outputs = { { ModIDs.Products.CanduRod, 2, "Y" } },
			Machines = { { Ids.Machines.ChemicalPlant2, 15 } },
		});

		add(registrator, new RecipeSpec(ModIDs.Recipes.HeavyWater,
				"An isotopic exchange process in which water, high-pressure steam, and acid react to " +
				"concentrate deuterium. The separation yields heavy water as the enriched fraction and " +
				"produces sour water as a byproduct to be treated or recycled.") {
			Inputs = { { Ids.Products.Water, 120, "A" }, { Ids.Products.SteamHi, 40, "B" }, { Ids.Products.Acid, 15, "C" } },
			Outputs = { { ModIDs.Products.HeavyWater, 100, "X" }, { Ids.Products.SourWater, 75, "Z" } },
			Machines = { { Ids.Machines.ChemicalPlant2, 30 } },
		});

		add(registrator, new RecipeSpec(ModIDs.Recipes.PrimarySteamGenerator,
				"Primary Steam Generation is the process in which heat from the pressurized " +
				"heavy\u2011water primary loop is transferred to ordinary water, converting it into " +
				"high\u2011pressure steam while the heavy water exits cooled but unchanged.") {
			Inputs = { { ModIDs.Products.HeavyWaterHigh, 192, "A" }, { Ids.Products.Water, 192, "B" } },
			Outputs = { { ModIDs.Products.HeavyWater, 192, "W" }, { Ids.Products.SteamHi, 192, "X" } },
			Machines = { { ModIDs.Machines.HeatExchangerCandu, 30 } },
		});

		// Needs the Super-Pressurized Heavy Water that only the Tritium Separator makes.
		add(registrator, new RecipeSpec(ModIDs.Recipes.PrimarySteamGeneratorSp,
				"Primary Steam Generation is the process in which heat from the super\u2011pressurized " +
				"heavy\u2011water primary loop is transferred to ordinary water, converting it into " +
				"super\u2011pressurized steam while the heavy water exits cooled down to its regular " +
				"high\u2011pressure form.") {
			Inputs = { { ModIDs.Products.HeavyWaterSp, 192, "A" }, { Ids.Products.Water, 192, "B" } },
			Outputs = { { ModIDs.Products.HeavyWaterHigh, 192, "W" }, { Ids.Products.SteamSp, 192, "X" } },
			Machines = { { ModIDs.Machines.HeatExchangerCandu, 30 } },
		});

		add(registrator, new RecipeSpec(ModIDs.Recipes.TritiumSeparation,
				"An isotopic separation process that draws off the dissolved tritium from the " +
				"tritium-rich, high-pressure heavy water produced by a CANDU 3 reactor's coolant loop, " +
				"yielding pure tritium and recovering Super-Pressurized Heavy Water.") {
			Inputs = { { ModIDs.Products.HeavyWaterHighTritium, 60, "A" } },
			Outputs = { { ModIDs.Products.Tritium, 12, "X" }, { ModIDs.Products.HeavyWaterSp, 60, "Y" } },
			Machines = { { ModIDs.Machines.TritiumSeparator, 15 } },
		});
	}

	/// <summary>Reuse of vanilla Spent Fuel, in the vanilla reprocessing plant.</summary>
	private static void registerDupicRecipes(ProtoRegistrator registrator) {
		// Unlike vanilla reprocessing it gives no plutonium: OREOX is a purely mechanical process.
		add(registrator, new RecipeSpec(ModIDs.Recipes.DupicRodReprocessing,
				"The OREOX process (repeated oxidation/reduction cycles) mechanically pulverizes and " +
				"re-sinters spent light-water-reactor fuel into new DUPIC fuel rods, without ever " +
				"chemically separating out plutonium.") {
			Inputs = { { Ids.Products.SpentFuel, 8, "E" }, { Ids.Products.Acid, 2, "C" } },
			Outputs = { { ModIDs.Products.DupicRod, 6, "X" }, { Ids.Products.FissionProduct, 2, "Z" } },
			Machines = { { Ids.Machines.NuclearFuelReprocessingPlant, 60 } },
		});

		// The only use of DUPIC Spent Fuel, as vanilla does with Spent Fuel and Spent MOX.
		// Blanket Fuel is a fluid, so it leaves from the fluid port J.
		add(registrator, new RecipeSpec(ModIDs.Recipes.DupicSpentFuelToBlanket,
				"Vitrifies DUPIC Spent Fuel — too isotopically degraded for further OREOX recycling — " +
				"into Blanket Fuel for a Fast Breeder Reactor's breeding blanket, exactly like regular " +
				"Spent Fuel or Spent MOX.") {
			Inputs = { { ModIDs.Products.DupicSpentFuel, 1, "E" }, { Ids.Products.Acid, 1, "C" }, { Ids.Products.MoltenGlass, 1, "A" }, { Ids.Products.Salt, 1, "B" } },
			Outputs = { { Ids.Products.BlanketFuel, 1, "J" }, { Ids.Products.FissionProduct, 1, "Z" } },
			Machines = { { Ids.Machines.NuclearFuelReprocessingPlant, 30 } },
		});
	}

	/// <summary>From vanilla Fission Product to Medical Supplies IV.</summary>
	private static void registerMedicineRecipes(ProtoRegistrator registrator) {
		// A tenth of the mass, because little of real fission products can be separated: for more
		// isotopes build more plants, do not raise the ratio.
		add(registrator, new RecipeSpec(ModIDs.Recipes.IsotopeSeparation,
				"Separates fission platinum-group metals and sealed Cs-137/Sr-90 sources out of Fission " +
				"Products, yielding a small quantity of stable, reusable Industrial Isotopes. Most of " +
				"the input mass remains Depleted Fission Products, still requiring radioactive waste " +
				"storage.") {
			Inputs = { { Ids.Products.FissionProduct, 20, "E" } },
			Outputs = { { ModIDs.Products.IndustrialIsotopes, 2, "X" }, { ModIDs.Products.DepletedFissionProducts, 18, "Y" } },
			Machines = { { Ids.Machines.NuclearFuelReprocessingPlant, 60 } },
		});

		add(registrator, new RecipeSpec(ModIDs.Recipes.PlasmaModuleAssembly,
				"Encases refined Plasma inside a sealed glass cartridge, producing a stable, " +
				"transportable Plasma Module ready to power advanced medical equipment.") {
			Inputs = { { ModIDs.Products.Plasma, 4, "A" }, { Ids.Products.Glass, 2, "D" } },
			Outputs = { { ModIDs.Products.PlasmaModule, 4, "Y" } },
			Machines = { { Ids.Machines.ChemicalPlant2, 20 } },
		});

		// No fixed ports: any of the three belts can carry any ingredient, as in vanilla assembly
		// recipes. Same three machines as vanilla Medical supplies III.
		add(registrator, new RecipeSpec(ModIDs.Recipes.MedicalSupplies4Assembly,
				"Combines Industrial Isotopes for nuclear medicine with Plasma Modules for advanced " +
				"plasma-based equipment, upgrading Medical Supplies III into the most advanced tier of " +
				"medical care.") {
			Inputs = { { Ids.Products.MedicalSupplies3, 8 }, { ModIDs.Products.PlasmaModule, 2 }, { ModIDs.Products.IndustrialIsotopes, 2 } },
			Outputs = { { ModIDs.Products.MedicalSupplies4, 8 } },
			Machines = { { Ids.Machines.AssemblyElectrifiedT2, 20 }, { Ids.Machines.AssemblyRoboticT1, 10 }, { Ids.Machines.AssemblyRoboticT2, 10, 2 } },
		});
	}

	/// <summary>Fuel, steam and plasma of the fusion reactor.</summary>
	private static void registerFusionRecipes(ProtoRegistrator registrator) {
		add(registrator, new RecipeSpec(ModIDs.Recipes.Deuterium) {
			Inputs = { { ModIDs.Products.HeavyWater, 20, "A" } },
			Outputs = { { ModIDs.Products.Deuterium, 15, "X" }, { Ids.Products.Oxygen, 5, "Y" } },
			Machines = { { Ids.Machines.ElectrolyzerT2, 15 } },
		});

		add(registrator, new RecipeSpec(ModIDs.Recipes.Tritium) {
			Inputs = { { ModIDs.External.RefinedLithium, 20 }, { Ids.Products.BlanketFuelEnriched, 15 } },
			Outputs = { { ModIDs.Products.Tritium, 19, "X" }, { ModIDs.Products.Helium, 15, "J" }, { Ids.Products.FissionProduct, 1 } },
			Machines = { { Ids.Machines.UraniumEnrichmentPlant, 15 } },
		});

		add(registrator, new RecipeSpec(ModIDs.Recipes.DtFuel,
				"Fusion Core Fuel is produced through the controlled combination of deuterium and " +
				"tritium, which are purified and compressed to create a high-energy isotopic mixture. " +
				"This compound ensures stability during storage and maximum efficiency in initiating " +
				"fusion, making it the operational standard for advanced next-generation reactors.") {
			Inputs = { { ModIDs.Products.Deuterium, 15, "A" }, { ModIDs.Products.Tritium, 15, "B" } },
			Outputs = { { ModIDs.Products.DtFuel, 30, "X" } },
			Machines = { { Ids.Machines.ChemicalPlant2, 15 } },
		});

		add(registrator, new RecipeSpec(ModIDs.Recipes.PrimarySteamGeneratorHelium,
				"Primary Steam Generation is the process in which heat from the pressurized helium " +
				"primary loop is transferred to ordinary water, converting it into " +
				"super\u2011pressurized steam while the helium exits cooled but unchanged.") {
			Inputs = { { ModIDs.Products.HeliumHot, 192, "A" }, { Ids.Products.Water, 192, "B" } },
			Outputs = { { ModIDs.Products.Helium, 192, "W" }, { Ids.Products.SteamSp, 192, "X" } },
			Machines = { { ModIDs.Machines.HeatExchangerCandu, 30 } },
		});

		add(registrator, new RecipeSpec(ModIDs.Recipes.RefinedPlasma,
				"A high-pressure filtration process that treats contaminated plasma by selectively " +
				"separating deuterium and tritium, producing a recoverable and reusable mixture. The " +
				"residual plasma is partially purified and ready for further refinement.") {
			Inputs = { { ModIDs.Products.PlasmaDirty, 15 } },
			Outputs = { { ModIDs.Products.PlasmaRefined, 12, "X" }, { ModIDs.Products.DtFuel, 3, "J" } },
			Machines = { { Ids.Machines.UraniumEnrichmentPlant, 15 } },
		});

		add(registrator, new RecipeSpec(ModIDs.Recipes.Plasma,
				"An advanced purification process that treats refined plasma by selectively removing " +
				"residual helium and the remaining impurities. The resulting plasma achieves a stable " +
				"and controlled composition, making it fully suitable for use in non-nuclear industrial " +
				"processes.") {
			Inputs = { { ModIDs.Products.PlasmaRefined, 12 } },
			Outputs = { { ModIDs.Products.Plasma, 10, "X" }, { ModIDs.Products.Helium, 2, "J" } },
			Machines = { { Ids.Machines.UraniumEnrichmentPlant, 15 } },
		});
	}

	/// <summary>Incineration Plant II.</summary>
	private static void registerPlasmaIncinerationRecipes(ProtoRegistrator registrator) {
		add(registrator, new RecipeSpec(ModIDs.Recipes.PlasmaTrash,
				"It uses plasma to incinerate waste, converting inorganic waste into slag and organic " +
				"waste into combustible gas. Water is used to cool the system, producing " +
				"super-pressurized steam.") {
			Inputs = { { ModIDs.Products.Plasma, 2, "C" }, { Ids.Products.Waste, 48 }, { Ids.Products.Water, 6, "D" } },
			Outputs = { { Ids.Products.Slag, 12, "Z" }, { Ids.Products.SteamSp, 6, "X" }, { Ids.Products.FuelGas, 12, "Y" } },
			Machines = { { ModIDs.Machines.IncinerationPlantT2, 20 } },
		});

		add(registrator, new RecipeSpec(ModIDs.Recipes.PlasmaTrashCompact,
				"It uses plasma to incinerate waste pressed, converting inorganic waste into slag and " +
				"organic waste into combustible gas. Water is used to cool the system, producing " +
				"super-pressurized steam.") {
			Inputs = { { ModIDs.Products.Plasma, 2, "C" }, { Ids.Products.WastePressed, 16 }, { Ids.Products.Water, 6, "D" } },
			Outputs = { { Ids.Products.Slag, 12, "Z" }, { Ids.Products.SteamSp, 6, "X" }, { Ids.Products.FuelGas, 12, "Y" } },
			Machines = { { ModIDs.Machines.IncinerationPlantT2, 20 } },
		});
	}

	/// <summary>
	/// Lets the player get rid of excess helium: a recipe with no output, on the vanilla smoke stacks. The
	/// rates are those of the vanilla gases there: 20 every 20 s on the small one, 15 times as much on
	/// the large one.
	/// </summary>
	private static void registerHeliumVenting(ProtoRegistrator registrator) {
		add(registrator, new RecipeSpec(ModIDs.Recipes.HeliumDischargedT2) {
			Inputs = { { ModIDs.Products.Helium, 30 } },
			Machines = { { Ids.Machines.SmokeStackLarge, 30, 15 } },
		});

		add(registrator, new RecipeSpec(ModIDs.Recipes.HeliumDischargedT1) {
			Inputs = { { ModIDs.Products.Helium, 30 } },
			Machines = { { Ids.Machines.SmokeStack, 30 } },
		});
	}

	/// <summary>Unlocked by the "Organic Pesticides" research.</summary>
	private static void registerFarmingRecipes(ProtoRegistrator registrator) {
		add(registrator, new RecipeSpec(ModIDs.Recipes.Bioethanol,
				"Bioethanol is an ethyl alcohol derived from plants, produced through the fermentation " +
				"of biomass such as corn, sugarcane, grains, or agricultural residues. It is considered " +
				"a renewable biofuel and is used both as a gasoline additive and in household stoves and " +
				"fireplaces, thanks to its clean combustion, which produces mainly water vapor and " +
				"carbon dioxide.") {
			Inputs = { { Ids.Products.Sugar, 8, "C" }, { Ids.Products.CarbonDioxide, 8, "A" }, { Ids.Products.Water, 8, "B" } },
			Outputs = { { Ids.Products.Ethanol, 12, "Y" }, { Ids.Products.WasteWater, 12, "Z" } },
			Machines = { { Ids.Machines.FermentationTank, 30 } },
		});

		add(registrator, new RecipeSpec(ModIDs.Recipes.OrganicPesticide,
				"Organic pesticides are pest control products derived from natural ingredients of " +
				"botanical, microbial, or mineral origin. Although they are chemical compounds, they are " +
				"derived from natural sources and tend to break down more quickly in the environment " +
				"than synthetic pesticides, making them generally less persistent and less harmful to " +
				"ecosystems and human health.") {
			Inputs = { { Ids.Products.Ethanol, 4 }, { Ids.Products.Biomass, 4 } },
			Outputs = { { ModIDs.External.Pesticide, 8 } },
			Machines = { { ModIDs.External.BioProcessor, 30 } },
		});
	}

	private static void add(ProtoRegistrator registrator, RecipeSpec spec) {
		ProtosDb db = registrator.PrototypesDb;
		RecipePlan plan = RecipeAvailability.Plan(
			spec.Inputs.Concat(spec.Outputs).Select(x => x.Product.Value),
			spec.Machines.Select(x => x.Machine.Value),
			id => db.Exists<ProductProto>(new Proto.ID(id)),
			id => db.Exists<MachineProto>(new Proto.ID(id)));

		if (!plan.CanRegister) {
			ProtoLookup.WarnMissing(plan.DescribeMissing(), $"recipe {spec.Id.Value}");
			return;
		}
		if (plan.MissingMachines.Count > 0) {
			ProtoLookup.WarnMissing(plan.DescribeMissing(), $"recipe {spec.Id.Value} on that machine");
		}

		RecipeBindingBuilder recipe = build(registrator, spec);
		foreach (MachineBinding binding in spec.Machines) {
			if (db.TryGetProto(binding.Machine, out MachineProto machine)) {
				recipe.BindTo(machine, binding.Seconds.Seconds(), binding.Multiplier);
			}
		}
	}

	private static RecipeBindingBuilder build(ProtoRegistrator registrator, RecipeSpec spec) {
		ProtosDb db = registrator.PrototypesDb;
		RecipeProtoBuilder.State builder = registrator.RecipeProtoBuilder.Start(spec.Id);
		if (spec.Description != null) {
			builder.Description(spec.Description);
		}
		if (spec.Outputs.Count == 0) {
			builder.EnableEmptyRecipe();
		}
		foreach (Ingredient input in spec.Inputs) {
			builder.AddInput(db.GetOrThrow<ProductProto>(input.Product), new Quantity(input.Quantity), input.Port ?? RecipeProtoBuilder.ANY_COMPATIBLE_PORT);
		}
		foreach (Ingredient output in spec.Outputs) {
			builder.AddOutput(db.GetOrThrow<ProductProto>(output.Product), new Quantity(output.Quantity), output.Port ?? RecipeProtoBuilder.ANY_COMPATIBLE_PORT);
		}
		return builder.BuildAndAdd();
	}
}
