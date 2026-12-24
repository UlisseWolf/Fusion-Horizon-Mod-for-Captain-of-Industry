using FusionHorizon.Data;
using Mafi;
using Mafi.Collections;
using Mafi.Core.Game;
using Mafi.Core.Mods;
using Mafi.Core.Prototypes;

namespace FusionHorizon;

/// <summary>
/// Entry point of the mod: the game creates the class named in <c>primary_mod_class_name</c> of
/// <c>manifest.json</c>. The mod registers prototypes through the public
/// <see cref="ProtoRegistrator"/>, using four products of Community Products (a required
/// dependency). It has no services, no saved state of its own and no Harmony patch. Its only
/// reflection is <see cref="LegacyProductMigration"/>, which loads those four products
/// from saves made with 0.3.0 or earlier.
/// </summary>
public sealed class FusionHorizonMod : IMod {

	/// <summary>Starts every line the mod writes in the game log.</summary>
	internal const string LOG_PREFIX = "[Fusion Horizon]";

	public bool IsUiOnly => false;

	public Option<IConfig> ModConfig => default;

	public ModManifest Manifest { get; private set; }

	public ModJsonConfig JsonConfig { get; }

	public FusionHorizonMod(ModManifest manifest) {
		Manifest = manifest;
		JsonConfig = new(this);
		Log.Info($"{LOG_PREFIX} {manifest.DisplayName} v{manifest.Version}");
	}

	/// <summary>
	/// The order matters: recipes look up products and machines, research looks up all the others.
	/// The reactors and most recipes need the Community Products products, so nothing is registered
	/// without them.
	/// </summary>
	public void RegisterPrototypes(ProtoRegistrator registrator) {
		Log.Info($"{LOG_PREFIX} Registering prototypes");
		if (!SharedProducts.AllRegistered(registrator.PrototypesDb)) {
			return;
		}

		registrator.RegisterData<ProductData>();
		registrator.RegisterData<MachineData>();
		registrator.RegisterData<ReactorData>();
		registrator.RegisterData<RecipesData>();
		registrator.RegisterData<ResearchData>();
	}

	/// <summary>
	/// Called after every mod's prototypes are registered and before a save's world state is read:
	/// the moment to let old product IDs resolve (see <see cref="LegacyProductMigration"/>).
	/// </summary>
	public void RegisterDependencies(DependencyResolverBuilder depBuilder, ProtosDb protosDb, bool gameWasLoaded) {
		if (gameWasLoaded) {
			LegacyProductMigration.BeginLoad(protosDb);
		}
	}

	// The rest of the IMod lifecycle, which this mod does not need.

	public void EarlyInit(DependencyResolver resolver) { }

	/// <summary>The save has been fully read by now; drops the temporary old-ID redirect.</summary>
	public void Initialize(DependencyResolver resolver, bool gameWasLoaded) {
		LegacyProductMigration.EndLoad();
	}

	public void MigrateJsonConfig(VersionSlim savedVersion, Dict<string, object> savedValues) { }

	public void Dispose() { }
}
