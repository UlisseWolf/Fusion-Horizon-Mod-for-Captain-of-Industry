using Mafi;
using Mafi.Base;
using Mafi.Core.Buildings.Storages.NuclearWaste;
using Mafi.Core.Mods;
using Mafi.Core.Population;
using Mafi.Core.Products;
using Mafi.Core.Prototypes;

namespace FusionHorizon.Data;

/// <summary>
/// Registers every product of the mod: fluids for pipes and tanks
/// (<see cref="FluidProductProto"/>) and unit products for belts (<see cref="CountableProductProto"/>).
///
/// English texts are written here; the game reads the other languages from
/// <c>Translations/&lt;lang&gt;.json</c> under the IDs <c>&lt;protoId&gt;__name</c> and
/// <c>&lt;protoId&gt;__desc</c>.
///
/// Two game systems find products by a parameter attached to them, not by a fixed list:
///  - the Clinic (<c>HospitalProto</c>) accepts every product that has a
///    <see cref="MedicalSuppliesParam"/>;
///  - the Radioactive Waste Storage turns a product with a <see cref="RadioactiveWasteParam"/> into
///    another one after some years. It stores any storable product with radioactivity above zero.
///
/// Products are registered in a fixed order: keep it, and add new ones at the end of their group.
/// Confidence: verified (the registered prototypes were compared with version 0.3.0, game 0.8.9).
/// </summary>
internal class ProductData : IModData {

	private const string ICONS_DIR = "Assets/FusionHorizon/ProductIcons/";
	private const string MODELS_DIR = "Assets/FusionHorizon/Model/";

	/// <summary>Units carried together on a belt, the same for all the mod's unit products.</summary>
	private static readonly Quantity MAX_QUANTITY_ON_BELT = new(3);

	/// <summary>Same as vanilla Spent Fuel.</summary>
	private const int SPENT_FUEL_RADIOACTIVITY = 2;

	/// <summary>Same as vanilla Fission Product.</summary>
	private const int FISSION_PRODUCT_RADIOACTIVITY = 6;

	/// <summary>Half of vanilla Fission Product's 100 years: the caesium and strontium are gone.</summary>
	private const int DEPLETED_FISSION_PRODUCTS_YEARS_TO_DECAY = 50;

	public void RegisterData(ProtoRegistrator registrator) {
		ProtosDb db = registrator.PrototypesDb;
		registerHeavyWaterAndFusionFluids(db);
		registerUnitProducts(db);
		addDecayOfDepletedFissionProducts(db);
		addHealthcareOfMedicalSupplies4(db);
	}

	private static void registerHeavyWaterAndFusionFluids(ProtosDb db) {
		addFluid(db, ModIDs.Products.HeavyWater, "Heavy Water",
			"Heavy Water is a deuterium\u2011enriched form of water used as a neutron moderator in " +
			"advanced nuclear reactors, enabling stable and efficient fission processes.",
			icon: "HeavyWater", isStorable: true, canBeDiscarded: true,
			color: new ColorRgba(111, 175, 203), pipeColor: new ColorRgba(28, 84, 104), pipeAccentColor: new ColorRgba(143, 232, 255));

		addFluid(db, ModIDs.Products.HeavyWaterHigh, "Heavy Water (High)",
			"Heavy Water (High) is a form of deuterium-water maintained at high pressures in the " +
			"primary circuit of a CANDU reactor, where it serves as both a moderator and a coolant, " +
			"exiting the reactor as a dense, hot, and energized fluid after absorbing heat from the " +
			"core.",
			icon: "HeavyWaterHigh", isStorable: false, canBeDiscarded: false,
			color: new ColorRgba(120, 191, 208), pipeColor: new ColorRgba(28, 84, 104), pipeAccentColor: new ColorRgba(245, 177, 134));

		// CANDU III coolant output: the Tritium Separator turns it into Tritium and Heavy Water
		// (Super-Pressurized).
		addFluid(db, ModIDs.Products.HeavyWaterHighTritium, "Heavy Water (High, Tritium-rich)",
			"A high-pressure form of heavy water drawn from the coolant loop of a CANDU 3 reactor. " +
			"Prolonged neutron exposure has enriched it with dissolved tritium, so it must be " +
			"processed by a Tritium Separator to recover the tritium and Super-Pressurized Heavy " +
			"Water before either can be reused.",
			icon: "HeavyWaterHighTritium", isStorable: false, canBeDiscarded: false,
			color: new ColorRgba(125, 140, 199), pipeColor: new ColorRgba(70, 60, 120), pipeAccentColor: new ColorRgba(196, 157, 212));

		// Made only by the Tritium Separator. It is the input of the super-pressurized steam recipe,
		// so that steam cannot be made cheaply from CANDU I/II's Heavy Water (High).
		addFluid(db, ModIDs.Products.HeavyWaterSp, "Heavy Water (Super-Pressurized)",
			"An even denser, super-pressurized form of heavy water, recovered by a Tritium Separator " +
			"alongside pure Tritium when splitting the tritium-rich coolant drawn from a CANDU 3 " +
			"reactor. Its extra pressure lets a heat exchanger raise ordinary water all the way to " +
			"super-pressurized steam.",
			icon: "HeavyWaterHighSuper", isStorable: false, canBeDiscarded: false,
			color: new ColorRgba(64, 224, 196), pipeColor: new ColorRgba(12, 92, 82), pipeAccentColor: new ColorRgba(255, 199, 89));

		addFluid(db, ModIDs.Products.Deuterium, "Deuterium",
			"Deuterium is the heavy isotope of hydrogen, which exists in gaseous form as D\u2082 " +
			"molecules. It is a light, stable, and non-radioactive gas used in nuclear and " +
			"scientific applications due to its unique isotopic properties.",
			icon: "Deuterium", isStorable: true, canBeDiscarded: false,
			color: new ColorRgba(67, 211, 219), pipeColor: new ColorRgba(40, 111, 216), pipeAccentColor: new ColorRgba(195, 207, 247));

		addFluid(db, ModIDs.Products.Helium, "Helium",
			"Helium is an extremely light, inert, and non-reactive noble gas. It is stable, " +
			"non-flammable, and is used in cryogenic, scientific, and industrial applications due to " +
			"its low density and complete lack of chemical reactivity.",
			icon: "Helium", isStorable: true, canBeDiscarded: true,
			color: new ColorRgba(138, 156, 160), pipeColor: new ColorRgba(71, 149, 154), pipeAccentColor: new ColorRgba(5, 66, 54));

		addFluid(db, ModIDs.Products.HeliumHot, "Helium (High)",
			"Helium (High) at High Pressure is a compressed noble gas brought to high temperatures " +
			"while retaining its complete chemical inertness. Under these conditions, it becomes an " +
			"extremely stable thermal fluid, ideal for advanced cooling systems, heat transfer, and " +
			"industrial processes that require a light, clean gas resistant to extreme temperatures.",
			icon: "HeliumHigh", isStorable: false, canBeDiscarded: false,
			color: new ColorRgba(138, 156, 160), pipeColor: new ColorRgba(71, 149, 154), pipeAccentColor: new ColorRgba(245, 177, 134));

		addFluid(db, ModIDs.Products.Tritium, "Tritium",
			"Tritium is a radioactive isotope of hydrogen, consisting of one proton and two " +
			"neutrons. It is a light, unstable gas that emits weak beta radiation and is used in " +
			"nuclear and scientific applications, as well as in the production of self-sustaining " +
			"light sources.",
			icon: "Tritium", isStorable: true, canBeDiscarded: false,
			color: new ColorRgba(130, 77, 194), pipeColor: new ColorRgba(176, 39, 166), pipeAccentColor: new ColorRgba(196, 157, 212));

		addFluid(db, ModIDs.Products.DtFuel, "Fusion Core Fuel",
			"Fusion Core Fuel is an advanced fuel for fusion reactors, consisting of an optimized " +
			"mixture of deuterium and tritium. It provides high energy density and enables highly " +
			"efficient fusion reactions, serving as the foundation for next-generation energy " +
			"systems.",
			icon: "DTFuel", isStorable: true, canBeDiscarded: false,
			color: new ColorRgba(141, 63, 227), pipeColor: new ColorRgba(58, 95, 138), pipeAccentColor: new ColorRgba(252, 196, 255));

		addFluid(db, ModIDs.Products.PlasmaDirty, "Plasma Dirty",
			"An ionized fluid extracted from a fusion reactor, containing gaseous impurities such as " +
			"deuterium, helium, and tritium. The mixture exhibits unstable behavior and irregular " +
			"luminosity due to the presence of light nuclei that have not fully fused. It is used as " +
			"a byproduct of the process or for studies of isotopic recombination.",
			icon: "PlasmaDirty", isStorable: false, canBeDiscarded: false,
			color: new ColorRgba(115, 0, 138), pipeColor: new ColorRgba(61, 90, 132), pipeAccentColor: new ColorRgba(43, 50, 61));

		addFluid(db, ModIDs.Products.PlasmaRefined, "Refined Plasma",
			"High-pressure plasma obtained by purifying raw plasma. It still contains residual " +
			"impurities and helium, making it more stable but not sufficiently pure. It requires a " +
			"further refining step before it can be used in non-nuclear industrial processes.",
			icon: "PlasmaRefined", isStorable: false, canBeDiscarded: false,
			color: new ColorRgba(185, 0, 222), pipeColor: new ColorRgba(95, 143, 212), pipeAccentColor: new ColorRgba(0, 62, 157));

		addFluid(db, ModIDs.Products.Plasma, "Plasma",
			"Fully purified plasma obtained from the final stage of refining treated plasma. It is " +
			"free of impurities and has a stable composition, making it suitable for use in advanced " +
			"industrial processes.",
			icon: "Plasma", isStorable: true, canBeDiscarded: true,
			color: new ColorRgba(226, 88, 255), pipeColor: new ColorRgba(163, 0, 163), pipeAccentColor: new ColorRgba(255, 133, 169));
	}

	private static void registerUnitProducts(ProtosDb db) {
		addUnit(db, ModIDs.Products.CanduRod, "CANDU Rod",
			"A CANDU fuel rod consisting of compacted uranium-bearing material enclosed in a sturdy " +
			"steel cladding, ready for use in heavy-water reactors.",
			prefab: "CanduRod_Final", icon: "CANDURod_Icon");

		// Made from vanilla Spent Fuel; only CANDU II and III burn it (see ReactorData).
		addUnit(db, ModIDs.Products.DupicRod, "DUPIC Rod",
			"A fuel rod fabricated directly from spent light-water-reactor fuel via the OREOX " +
			"process — repeated oxidation/reduction cycles that mechanically pulverize and re-sinter " +
			"the spent fuel into new pellets, without ever chemically separating out plutonium. " +
			"Still fissile enough for a heavy-water-moderated CANDU reactor, though less refined " +
			"than dedicated CANDU or MOX rods. Usable only in CANDU II and CANDU III reactors.",
			prefab: "DupicRod_Final", icon: "DUPICRod_Icon");

		// Not vanilla Spent Fuel, so that it cannot go back into DUPIC rod reprocessing: its only use
		// is Blanket Fuel for the Fast Breeder Reactor.
		addUnit(db, ModIDs.Products.DupicSpentFuel, "DUPIC Spent Fuel",
			"Spent fuel discharged from a DUPIC Rod burned in a CANDU II or III reactor. Having " +
			"already been irradiated once in a light-water reactor before being refabricated into a " +
			"DUPIC Rod, its isotopic composition is too degraded for the simple mechanical OREOX " +
			"process to recycle a second time — it can no longer be reprocessed back into more DUPIC " +
			"Rods. It can still be reprocessed into Blanket Fuel for a Fast Breeder Reactor's " +
			"breeding blanket, same as regular Spent Fuel or Spent MOX.",
			prefab: "DupicSpentFuel", icon: "DupicSpentFuel_Icon", radioactivity: SPENT_FUEL_RADIOACTIVITY);

		// Radioactive, but without a RadioactiveWasteParam: it is a product to use, and must not decay
		// into something else while it is stored.
		addUnit(db, ModIDs.Products.IndustrialIsotopes, "Industrial Isotopes",
			"A refined mix of fission platinum-group metals (ruthenium, rhodium, palladium) and " +
			"sealed radioactive sources (caesium-137, strontium-90), separated out from Fission " +
			"Products. Stable and safe to store and transport as-is, unlike short-lived medical " +
			"isotopes such as technetium-99m. Used in advanced medical supply manufacturing.",
			prefab: "IndustrialIsotopes_Final", icon: "IndustrialIsotopes_Icon", radioactivity: SPENT_FUEL_RADIOACTIVITY);

		// Not vanilla Fission Product, so that it cannot be separated a second time.
		addUnit(db, ModIDs.Products.DepletedFissionProducts, "Depleted Fission Products",
			"The residual mix left over after Industrial Isotopes have been separated out of Fission " +
			"Products. Having lost its caesium-137/strontium-90 fraction — the isotopes that " +
			"dominate activity on a human timescale — it becomes safe to dispose of somewhat sooner " +
			"than untreated Fission Products, but must still be kept in radioactive waste storage " +
			"until it decays.",
			prefab: "DepletedFissionProducts_Final", icon: "DepletedFissionProducts_Icon", radioactivity: FISSION_PRODUCT_RADIOACTIVITY);

		// Turns Plasma, a fluid, into a unit product that the assembly plants can take.
		addUnit(db, ModIDs.Products.PlasmaModule, "Plasma Module",
			"A sealed glass-encased cartridge containing refined plasma, built to power advanced " +
			"medical equipment such as plasma scalpels and sterilization systems — plasma medicine " +
			"devices use sealed modules like this rather than raw plasma directly.",
			prefab: "PlasmaModule_Final", icon: "PlasmaModule_Icon");

		addUnit(db, ModIDs.Products.MedicalSupplies4, "Medical Supplies IV",
			"The most advanced tier of medical supplies, combining Industrial Isotopes for nuclear " +
			"medicine (diagnostics, radiotherapy) with Plasma Modules for advanced plasma-based " +
			"medical equipment such as plasma scalpels and sterilization systems.",
			prefab: "MedicalSupplies4_Final", icon: "MedicalSupplies4_Icon");
	}

	private static void addDecayOfDepletedFissionProducts(ProtosDb db) {
		if (db.TryFind(Ids.Products.RetiredWaste, "decay of Depleted Fission Products", out ProductProto retiredWaste)) {
			db.GetOrThrow<ProductProto>(ModIDs.Products.DepletedFissionProducts)
				.AddParam(new RadioactiveWasteParam(DEPLETED_FISSION_PRODUCTS_YEARS_TO_DECAY, retiredWaste.Id));
		}
	}

	/// <summary>
	/// One step after vanilla Medical supplies I to III (Mafi.Base 0.8.9): unity 0.5, 0.75, 1;
	/// health 15 %, 20 %, 25 %; mortality 0.6 %, 1 %, 1.4 %. Unity and health continue the vanilla
	/// steps; mortality rises by 0.5 instead of 0.4 points.
	/// </summary>
	private static void addHealthcareOfMedicalSupplies4(ProtosDb db) {
		db.GetOrThrow<ProductProto>(ModIDs.Products.MedicalSupplies4)
			.AddParam(new MedicalSuppliesParam(1.25.Upoints(), 30.Percent(), 1.9.Percent()));
	}

	private static void addFluid(
			ProtosDb db, ProductProto.ID id, string name, string description, string icon,
			bool isStorable, bool canBeDiscarded,
			ColorRgba color, ColorRgba pipeColor, ColorRgba pipeAccentColor) {
		db.Add(new FluidProductProto(
			id: id,
			strings: Proto.CreateStr(id, name, description),
			isStorable: isStorable,
			canBeDiscarded: canBeDiscarded,
			isWaste: false,
			graphics: new FluidProductProto.Gfx(
				prefabPath: Option<string>.None,
				customIconPath: ICONS_DIR + icon + ".png",
				color: color,
				transportColor: pipeColor,
				transportAccentColor: pipeAccentColor)));
	}

	private static void addUnit(
			ProtosDb db, ProductProto.ID id, string name, string description, string prefab, string icon,
			int radioactivity = 0) {
		db.Add(new CountableProductProto(
			id: id,
			strings: Proto.CreateStr(id, name, description),
			maxQuantityPerTransportedProduct: MAX_QUANTITY_ON_BELT,
			isStorable: true,
			radioactivity: radioactivity,
			isWaste: false,
			graphics: new CountableProductProto.Gfx(
				prefabPath: MODELS_DIR + prefab + ".prefab",
				customIconPath: ICONS_DIR + icon + ".png",
				packingMode: CountableProductStackingMode.Auto,
				allowPackingNoise: false)));
	}
}
