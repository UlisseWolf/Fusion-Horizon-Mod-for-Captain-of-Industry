using System.Collections.Generic;
using Mafi;
using Mafi.Base;
using Mafi.Collections.ImmutableCollections;
using Mafi.Core.Entities.Static;
using Mafi.Core.Factory.NuclearReactors;
using Mafi.Core.Mods;
using Mafi.Core.Products;
using Mafi.Core.Prototypes;

namespace FusionHorizon.Data;

/// <summary>
/// Registers the CANDU fission reactors I to III and the fusion reactor.
///
/// They are the base game's own reactor type, <see cref="NuclearReactorProto"/>, which has no
/// builder and is created directly, as <c>Mafi.Base.Prototypes.Buildings.NuclearReactorsData</c>
/// does. A reactor has two separate loops: the main one, where vanilla turns water into steam, and
/// the emergency cooling one. Here both carry heavy water (CANDU) or helium (fusion), and the
/// Heat Exchanger makes the steam.
///
/// Every number is the one of the vanilla reactor each tier is based on, unless a comment says
/// otherwise: CANDU I is the Nuclear reactor, CANDU II the Nuclear reactor II, fusion the Fast
/// breeder reactor. Power level, step quantity and duration set the reactor's heat balance, so
/// change them only together.
///
/// Confidence: verified (the registered prototypes were compared with version 0.3.0 and with the
/// vanilla reactors, game 0.8.9).
/// </summary>
internal class ReactorData : IModData {

	/// <summary>Main loop quantity per power level and step; the same in all vanilla reactors.</summary>
	private static readonly Quantity LOOP_QUANTITY_PER_STEP = new(16);

	/// <summary>Step length of all vanilla reactors (<c>BoilersData.DURATION</c>).</summary>
	private static readonly Duration STEP_DURATION = 10.Seconds();

	/// <summary>Vanilla burn time of uranium and MOX rods.</summary>
	private static readonly Duration ENRICHED_ROD_DURATION = 120.Seconds();

	/// <summary>Half an enriched rod: a CANDU rod is natural, not enriched, uranium.</summary>
	private static readonly Duration CANDU_ROD_DURATION = 60.Seconds();

	/// <summary>Between the two: DUPIC rods are made of fuel that has already burned once.</summary>
	private static readonly Duration DUPIC_ROD_DURATION = 80.Seconds();

	// Ports, as named in ReactorLayouts.
	private const string LOOP_IN_PORTS = "AB";
	private const string LOOP_OUT_PORTS = "XY";
	private const char FUEL_IN_PORT = 'F';
	private const char FUEL_OUT_PORT = 'S';
	private const char COOLANT_IN_PORT = 'D';
	private const char COOLANT_OUT_PORT = 'W';
	private const char PLASMA_FUEL_IN_PORT = 'Q';
	private const char PLASMA_OUT_PORT = 'E';

	private const string CANDU_FUEL_ICON = "Assets/Base/Buildings/NuclearReactors/Shared/MoxReactorFuelIcon.svg";
	private const float CANDU_GLOW = 3.5f;
	private const float FUSION_GLOW = 9f;

	public void RegisterData(ProtoRegistrator registrator) {
		registerCanduReactors(registrator);
		registerFusionReactor(registrator);
	}

	private static void registerCanduReactors(ProtoRegistrator registrator) {
		NuclearReactorProto? canduT1 = tryAddCanduT1(registrator);
		NuclearReactorProto? canduT2 = tryAddCanduT2(registrator);
		NuclearReactorProto? canduT3 = tryAddCanduT3(registrator);

		// In-place upgrades, as vanilla does from Nuclear reactor to Nuclear reactor II.
		if (canduT1 != null && canduT2 != null) {
			canduT1.SetNextTier(canduT2);
		}
		if (canduT2 != null && canduT3 != null) {
			canduT2.SetNextTier(canduT3);
		}
	}

	private static NuclearReactorProto? tryAddCanduT1(ProtoRegistrator registrator) {
		ProtosDb db = registrator.PrototypesDb;
		return tryAddCandu(
			registrator, ModIDs.Machines.CanduReactorT1, "CANDU Nuclear Reactor",
			"A thermal CANDU reactor that sustains a nuclear chain reaction using enriched uranium " +
			"rods or natural uranium rods. The reaction releases a large amount of energy, which is " +
			"used to generate steam. At maximum power, this plant can generate up to 90 MW of " +
			"electricity. Warning: Spent fuel is radioactive and can pose a health risk to the " +
			"public if not stored in a specialized facility.",
			ReactorLayouts.ParseCanduT1(registrator),
			Costs.Buildings.NuclearReactor.MapToEntityCosts(registrator),
			prefabPath: "Assets/Base/Buildings/NuclearReactors/NuclearReactorT1.prefab",
			iconPath: BuildingIconPaths.Repainted(ModIDs.Machines.CanduReactorT1),
			maxPowerLevel: 3,
			fuelCapacity: 40,
			minFuelToOperate: 16,
			loopOut: db.GetOrThrow<ProductProto>(ModIDs.Products.HeavyWaterHigh),
			computing: Computing.Zero,
			fuels: findFuels(db, "CANDU I",
				(Ids.Products.UraniumRod, Ids.Products.SpentFuel, ENRICHED_ROD_DURATION),
				(ModIDs.Products.CanduRod, Ids.Products.SpentFuel, CANDU_ROD_DURATION)));
	}

	private static NuclearReactorProto? tryAddCanduT2(ProtoRegistrator registrator) {
		ProtosDb db = registrator.PrototypesDb;
		return tryAddCandu(
			registrator, ModIDs.Machines.CanduReactorT2, "CANDU Nuclear Reactor II",
			"An advanced thermal CANDU reactor with higher energy efficiency, capable of using MOX " +
			"fuel and automatically adjusting its power level (if rated power is available). At " +
			"maximum power, this plant can generate up to 120 MW of electricity.",
			ReactorLayouts.ParseCanduT2(registrator),
			Costs.Buildings.NuclearReactorT2.MapToEntityCosts(registrator),
			prefabPath: "Assets/Base/Buildings/NuclearReactors/NuclearReactorT2.prefab",
			iconPath: BuildingIconPaths.Repainted(ModIDs.Machines.CanduReactorT2),
			maxPowerLevel: 4,
			fuelCapacity: 40,
			minFuelToOperate: 16,
			loopOut: db.GetOrThrow<ProductProto>(ModIDs.Products.HeavyWaterHigh),
			computing: Computing.FromTFlops(12),
			fuels: findAdvancedCanduFuels(db, "CANDU II"));
	}

	/// <summary>
	/// Uses CANDU II's layout, model and costs until it has its own. Its power level and step quantity
	/// are also CANDU II's: like the vanilla Fast breeder reactor, which doubles Nuclear reactor II's
	/// power with the same two numbers, it is stronger because it puts out a more valuable fluid
	/// (tritium-rich heavy water, in both loops), so its heat balance stays the proven one. The double
	/// fuel store and computing have no recorded reason.
	/// </summary>
	private static NuclearReactorProto? tryAddCanduT3(ProtoRegistrator registrator) {
		ProtosDb db = registrator.PrototypesDb;
		return tryAddCandu(
			registrator, ModIDs.Machines.CanduReactorT3, "CANDU Nuclear Reactor III",
			"A further-refined thermal CANDU reactor, more powerful than CANDU II, capable of using " +
			"MOX fuel and automatically adjusting its power level (if rated power is available). Its " +
			"more energetic core enriches its entire water circuit with dissolved tritium, so all " +
			"three coolant/steam outlets exit as tritium-rich high-pressure heavy water instead of " +
			"the regular kind, requiring a Tritium Separator to recover both substances. At maximum " +
			"power, this plant can generate up to 240 MW of electricity.",
			ReactorLayouts.ParseCanduT2(registrator),
			Costs.Buildings.NuclearReactorT2.MapToEntityCosts(registrator),
			prefabPath: "Assets/Base/Buildings/NuclearReactors/NuclearReactorT2.prefab",
			iconPath: BuildingIconPaths.Vanilla(Ids.Buildings.NuclearReactorT2),
			maxPowerLevel: 4,
			fuelCapacity: 80,
			minFuelToOperate: 32,
			loopOut: db.GetOrThrow<ProductProto>(ModIDs.Products.HeavyWaterHighTritium),
			computing: Computing.FromTFlops(24),
			fuels: findAdvancedCanduFuels(db, "CANDU III"));
	}

	private static ImmutableArray<NuclearReactorProto.FuelData> findAdvancedCanduFuels(ProtosDb db, string reactor) =>
		findFuels(db, reactor,
			(Ids.Products.MoxRod, Ids.Products.SpentMox, ENRICHED_ROD_DURATION),
			(Ids.Products.UraniumRod, Ids.Products.SpentFuel, ENRICHED_ROD_DURATION),
			(ModIDs.Products.CanduRod, Ids.Products.SpentFuel, CANDU_ROD_DURATION),
			(ModIDs.Products.DupicRod, ModIDs.Products.DupicSpentFuel, DUPIC_ROD_DURATION));

	/// <summary>The fuels whose rod and spent product both exist, in the given order.</summary>
	private static ImmutableArray<NuclearReactorProto.FuelData> findFuels(
			ProtosDb db, string reactor,
			params (ProductProto.ID Rod, ProductProto.ID Spent, Duration Duration)[] fuels) {
		var found = new List<NuclearReactorProto.FuelData>();
		foreach ((ProductProto.ID rodId, ProductProto.ID spentId, Duration duration) in fuels) {
			string feature = $"fuel {rodId.Value} in {reactor}";
			if (db.TryFind(rodId, feature, out ProductProto rod) && db.TryFind(spentId, feature, out ProductProto spent)) {
				found.Add(new NuclearReactorProto.FuelData(rod, spent, duration));
			}
		}
		return found.ToImmutableArray();
	}

	private static NuclearReactorProto? tryAddCandu(
			ProtoRegistrator registrator, StaticEntityProto.ID id, string name, string description,
			Mafi.Core.Entities.Static.Layout.EntityLayout layout, EntityCosts costs, string prefabPath, string iconPath,
			int maxPowerLevel, int fuelCapacity, int minFuelToOperate, ProductProto loopOut, Computing computing,
			ImmutableArray<NuclearReactorProto.FuelData> fuels) {
		if (fuels.IsEmpty) {
			Log.Warning($"{FusionHorizonMod.LOG_PREFIX} No fuel left for {name}. Skipping the reactor.");
			return null;
		}

		ProductProto heavyWater = registrator.PrototypesDb.GetOrThrow<ProductProto>(ModIDs.Products.HeavyWater);
		return registrator.PrototypesDb.Add(new NuclearReactorProto(
			id: id,
			strings: Proto.CreateStr(id, name, description),
			layout: layout,
			costs: costs,
			maxPowerLevel: maxPowerLevel,
			fuelCapacity: new Quantity(fuelCapacity),
			minFuelToOperate: new Quantity(minFuelToOperate),
			waterInPerStep: heavyWater.WithQuantity(LOOP_QUANTITY_PER_STEP),
			steamOutPerStep: loopOut.WithQuantity(LOOP_QUANTITY_PER_STEP),
			waterInPorts: LOOP_IN_PORTS,
			steamOutPorts: LOOP_OUT_PORTS,
			processDuration: STEP_DURATION,
			fuelPairs: fuels,
			fuelInPort: FUEL_IN_PORT,
			fuelOutPort: FUEL_OUT_PORT,
			coolantIn: heavyWater,
			coolantOut: loopOut,
			coolantInPort: COOLANT_IN_PORT,
			coolantOutPort: COOLANT_OUT_PORT,
			leakRadiationOnMeltdown: true,
			destroyFuelOnMeltdown: false,
			computingConsumed: computing,
			enrichment: Option.None,
			graphics: createGraphics(registrator, prefabPath, iconPath, CANDU_FUEL_ICON, CANDU_GLOW)));
	}

	/// <summary>
	/// Besides burning fuel, the vanilla Fast breeder reactor slowly turns blanket fuel into enriched
	/// blanket fuel ("enrichment"). The fusion reactor uses the same mechanism to turn part of its fuel
	/// into dirty plasma, through its own ports.
	/// </summary>
	private static void registerFusionReactor(ProtoRegistrator registrator) {
		ProtosDb db = registrator.PrototypesDb;
		ProductProto helium = db.GetOrThrow<ProductProto>(ModIDs.Products.Helium);
		ProductProto heliumHot = db.GetOrThrow<ProductProto>(ModIDs.Products.HeliumHot);
		ProductProto dtFuel = db.GetOrThrow<ProductProto>(ModIDs.Products.DtFuel);
		StaticEntityProto.ID id = ModIDs.Machines.FusionReactorT1;

		db.Add(new NuclearReactorProto(
			id: id,
			strings: Proto.CreateStr(id, "Fusion Nuclear Reactor",
				"The nuclear fusion reactor is an advanced system designed to fuse light nuclei, such as " +
				"deuterium and tritium, generating enormous amounts of clean energy. It works by " +
				"creating extreme conditions of temperature and pressure that allow the nuclei to fuse, " +
				"releasing energy in a continuous and controlled manner. It represents the most " +
				"promising technology for achieving a stable, safe, and virtually inexhaustible energy " +
				"source. It operates at higher temperatures to produce very high-pressure steam (800 " +
				"\u00b0C). If the core overheats and emergency cooling is unavailable, the reactor " +
				"automatically shuts down by draining the molten fuel, resulting in the total loss of " +
				"the fuel and damage to the reactor. At maximum power, this plant can supply up to 240 " +
				"MW of electrical energy."),
			layout: ReactorLayouts.ParseFusion(registrator),
			costs: Costs.Buildings.NuclearReactorT3.MapToEntityCosts(registrator),
			maxPowerLevel: 4,
			fuelCapacity: new Quantity(160),
			minFuelToOperate: new Quantity(80),
			waterInPerStep: helium.WithQuantity(LOOP_QUANTITY_PER_STEP),
			steamOutPerStep: heliumHot.WithQuantity(LOOP_QUANTITY_PER_STEP),
			waterInPorts: LOOP_IN_PORTS,
			steamOutPorts: LOOP_OUT_PORTS,
			processDuration: STEP_DURATION,
			fuelPairs: ImmutableArray.Create(new NuclearReactorProto.FuelData(dtFuel, helium, 15.Seconds())),
			fuelInPort: FUEL_IN_PORT,
			fuelOutPort: FUEL_OUT_PORT,
			coolantIn: helium,
			coolantOut: heliumHot,
			coolantInPort: COOLANT_IN_PORT,
			coolantOutPort: COOLANT_OUT_PORT,
			leakRadiationOnMeltdown: false,
			destroyFuelOnMeltdown: true,
			computingConsumed: Computing.FromTFlops(18),
			enrichment: Option.Some(createPlasmaExtraction(db, dtFuel)),
			graphics: createGraphics(registrator,
				"Assets/Base/Buildings/NuclearReactors/FastReactor.prefab",
				BuildingIconPaths.Vanilla(Ids.Buildings.FastBreederReactor), Option<string>.None, FUSION_GLOW)));
	}

	/// <summary>All numbers are those of the vanilla Fast breeder reactor's enrichment.</summary>
	private static NuclearReactorProto.EnrichmentData createPlasmaExtraction(ProtosDb db, ProductProto dtFuel) =>
		new(
			inputProduct: dtFuel,
			inPort: PLASMA_FUEL_IN_PORT,
			outputProduct: db.GetOrThrow<ProductProto>(ModIDs.Products.PlasmaDirty),
			outPort: PLASMA_OUT_PORT,
			processedPerLevel: new PartialQuantity(1),
			buffersCapacity: new Quantity(320),
			destroyContentOnMeltdown: true,
			enrichmentSteps: ImmutableArray.Create(
				new NuclearReactorProto.EnrichmentStepData(fuelMultiplier: 50.Percent(), breedingRatio: 0, steamReductionDiv: 1),
				new NuclearReactorProto.EnrichmentStepData(fuelMultiplier: Percent.Hundred, breedingRatio: 1, steamReductionDiv: 1),
				new NuclearReactorProto.EnrichmentStepData(fuelMultiplier: Percent.Hundred, breedingRatio: 3, steamReductionDiv: 4)),
			defaultEnrichmentStep: 1);

	/// <summary>
	/// No sound prefab: since 0.8.8 the game takes building sounds from its own sound bindings, and the
	/// old <c>ReactorSound.prefab</c> no longer exists.
	/// </summary>
	private static NuclearReactorProto.Gfx createGraphics(
			ProtoRegistrator registrator, string prefabPath, string iconPath, Option<string> fuelIconPath,
			float maxEmissionIntensity) =>
		new(
			prefabPath: prefabPath,
			categories: registrator.GetCategoriesProtos(Ids.ToolbarCategories.Power_Nuclear),
			soundPrefabPath: Option<string>.None,
			fuelIconPath: fuelIconPath,
			maxEmissionIntensity: maxEmissionIntensity,
			customIconPath: iconPath);
}
