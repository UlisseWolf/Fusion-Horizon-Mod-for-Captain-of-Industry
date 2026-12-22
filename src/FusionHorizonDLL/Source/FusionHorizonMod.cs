using FusionHorizon.Data;
using Mafi;
using Mafi.Collections;
using Mafi.Core.Game;
using Mafi.Core.Mods;
using Mafi.Core.Prototypes;

namespace FusionHorizon;

/// <summary>
/// Entry point of the mod: the game creates the class named in <c>primary_mod_class_name</c> of
/// <c>manifest.json</c>. The mod only registers prototypes, through the public
/// <see cref="ProtoRegistrator"/>. It has no services, no saved state of its own, no Harmony patch and
/// no reflection.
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
	/// </summary>
	public void RegisterPrototypes(ProtoRegistrator registrator) {
		Log.Info($"{LOG_PREFIX} Registering prototypes");

		registrator.RegisterData<ProductData>();
		registrator.RegisterData<MachineData>();
		registrator.RegisterData<ReactorData>();
		registrator.RegisterData<RecipesData>();
		registrator.RegisterData<ResearchData>();
	}

	// The rest of the IMod lifecycle, which this mod does not need.

	public void RegisterDependencies(DependencyResolverBuilder depBuilder, ProtosDb protosDb, bool gameWasLoaded) { }

	public void EarlyInit(DependencyResolver resolver) { }

	public void Initialize(DependencyResolver resolver, bool gameWasLoaded) { }

	public void MigrateJsonConfig(VersionSlim savedVersion, Dict<string, object> savedValues) { }

	public void Dispose() { }
}
