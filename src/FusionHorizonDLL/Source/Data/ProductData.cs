using Mafi;
using Mafi.Base;
using Mafi.Core.Buildings.Storages.NuclearWaste;
using Mafi.Core.Mods;
using Mafi.Core.Population;
using Mafi.Core.Products;
using Mafi.Core.Prototypes;

namespace FusionHorizon.Data;

/// <summary>
/// Registers the seven intermediates that only this mod's chains use: fluids for pipes
/// (<see cref="FluidProductProto"/>) and a unit product for belts (<see cref="CountableProductProto"/>).
/// Community Products registers the other 12 products, so that other mods can use them too
/// (<see cref="ModIDs.Products"/>, <see cref="SharedProducts"/>).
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
/// Community Products leaves rules like these to the mods that use its products, so this mod adds
/// both parameters to the Community Products prototypes, with the same values as in 0.3.0.
///
/// Products are registered in a fixed order: keep it, and add new ones at the end of their group.
/// Confidence: verified (every value is the one compared with version 0.3.0 on game 0.8.9, before
/// 12 of the products moved to Community Products). Not yet tested in game together with
/// Community Products.
/// </summary>
internal class ProductData : IModData {

	private const string ICONS_DIR = "Assets/FusionHorizon/ProductIcons/";
	private const string MODELS_DIR = "Assets/FusionHorizon/Model/";

	/// <summary>Units carried together on a belt, the same as the shared unit products.</summary>
	private static readonly Quantity MAX_QUANTITY_ON_BELT = new(3);

	/// <summary>Half of vanilla Fission Product's 100 years: the caesium and strontium are gone.</summary>
	private const int DEPLETED_FISSION_PRODUCTS_YEARS_TO_DECAY = 50;

	public void RegisterData(ProtoRegistrator registrator) {
		ProtosDb db = registrator.PrototypesDb;
		registerFluids(db);
		registerUnitProducts(db);
		addDecayOfDepletedFissionProducts(db);
		addHealthcareOfMedicalSupplies4(db);
	}

	private static void registerFluids(ProtosDb db) {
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

		addFluid(db, ModIDs.Products.HeliumHot, "Helium (High)",
			"Helium (High) at High Pressure is a compressed noble gas brought to high temperatures " +
			"while retaining its complete chemical inertness. Under these conditions, it becomes an " +
			"extremely stable thermal fluid, ideal for advanced cooling systems, heat transfer, and " +
			"industrial processes that require a light, clean gas resistant to extreme temperatures.",
			icon: "HeliumHigh", isStorable: false, canBeDiscarded: false,
			color: new ColorRgba(138, 156, 160), pipeColor: new ColorRgba(71, 149, 154), pipeAccentColor: new ColorRgba(245, 177, 134));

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
	}

	private static void registerUnitProducts(ProtosDb db) {
		// Turns Plasma, a fluid, into a unit product that the assembly plants can take.
		addUnit(db, ModIDs.Products.PlasmaModule, "Plasma Module",
			"A sealed glass-encased cartridge containing refined plasma, built to power advanced " +
			"medical equipment such as plasma scalpels and sterilization systems — plasma medicine " +
			"devices use sealed modules like this rather than raw plasma directly.",
			prefab: "PlasmaModule_Final", icon: "PlasmaModule_Icon");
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
			ProtosDb db, ProductProto.ID id, string name, string description, string prefab, string icon) {
		db.Add(new CountableProductProto(
			id: id,
			strings: Proto.CreateStr(id, name, description),
			maxQuantityPerTransportedProduct: MAX_QUANTITY_ON_BELT,
			isStorable: true,
			radioactivity: 0,
			isWaste: false,
			graphics: new CountableProductProto.Gfx(
				prefabPath: MODELS_DIR + prefab + ".prefab",
				customIconPath: ICONS_DIR + icon + ".png",
				packingMode: CountableProductStackingMode.Auto,
				allowPackingNoise: false)));
	}
}
