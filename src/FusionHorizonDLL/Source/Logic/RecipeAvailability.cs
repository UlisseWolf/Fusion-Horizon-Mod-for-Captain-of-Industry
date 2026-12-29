using System;
using System.Collections.Generic;
using System.Linq;

namespace FusionHorizon.Logic;

/// <summary>
/// Decides what to do with a recipe when prototypes it refers to are not in the game, for example
/// because a game or Recipes++ update removed or renamed one:
///
///  - a recipe with a missing product cannot run anywhere, so it is not registered;
///  - a missing machine only loses its own binding, the recipe still runs on the others;
///  - a recipe left with no machine is not registered.
///
/// Plain C# on string IDs, with no game type, so that <c>tests/LogicTests</c> can run it.
/// </summary>
public static class RecipeAvailability {

	public static RecipePlan Plan(
			IEnumerable<string> productIds, IEnumerable<string> machineIds,
			Func<string, bool> productExists, Func<string, bool> machineExists) {
		List<string> missingProducts = productIds.Where(id => !productExists(id)).Distinct().ToList();
		List<string> missingMachines = machineIds.Where(id => !machineExists(id)).Distinct().ToList();
		bool anyMachineLeft = machineIds.Any(machineExists);
		return new RecipePlan(missingProducts.Count == 0 && anyMachineLeft, missingProducts, missingMachines);
	}
}

/// <summary>What <see cref="RecipeAvailability"/> decided for one recipe.</summary>
public sealed class RecipePlan {

	public bool CanRegister { get; }

	public IReadOnlyList<string> MissingProducts { get; }

	public IReadOnlyList<string> MissingMachines { get; }

	public RecipePlan(bool canRegister, IReadOnlyList<string> missingProducts, IReadOnlyList<string> missingMachines) {
		CanRegister = canRegister;
		MissingProducts = missingProducts;
		MissingMachines = missingMachines;
	}

	/// <summary>The missing IDs as one readable text for the game log, empty when nothing is missing.</summary>
	public string DescribeMissing() => string.Join(", ", MissingProducts.Concat(MissingMachines));
}
