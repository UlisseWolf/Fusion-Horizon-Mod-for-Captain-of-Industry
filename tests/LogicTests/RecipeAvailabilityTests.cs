using System;
using System.Linq;
using FusionHorizon.Logic;

namespace FusionHorizon.Tests;

/// <summary>What happens to a recipe when a game or mod update removes something it needs.</summary>
internal static class RecipeAvailabilityTests {

	private static readonly string[] PRODUCTS = { "water", "steam" };
	private static readonly string[] MACHINES = { "small", "large" };

	public static void Register(TestRunner runner) {
		runner.Add("a recipe with everything available is registered", nothingMissing);
		runner.Add("a missing product skips the recipe and is named", missingProduct);
		runner.Add("a missing machine keeps the recipe on the others", missingMachine);
		runner.Add("no machine left skips the recipe", noMachineLeft);
		runner.Add("a recipe bound to no machine is skipped", noMachineAtAll);
		runner.Add("a product used as input and output is reported once", repeatedProductReportedOnce);
		runner.Add("missing products and machines are described together", describesProductsAndMachines);
	}

	private static void nothingMissing() {
		RecipePlan plan = planWithout();
		Assert.Equal(true, plan.CanRegister, "can register");
		Assert.Equal("", plan.DescribeMissing(), "description");
	}

	private static void missingProduct() {
		RecipePlan plan = planWithout("steam");
		Assert.Equal(false, plan.CanRegister, "can register");
		Assert.Equal("steam", plan.DescribeMissing(), "description");
	}

	private static void missingMachine() {
		RecipePlan plan = planWithout("small");
		Assert.Equal(true, plan.CanRegister, "can register");
		Assert.Equal(1, plan.MissingMachines.Count, "missing machines");
		Assert.Equal("small", plan.MissingMachines[0], "missing machine");
	}

	private static void noMachineLeft() {
		Assert.Equal(false, planWithout("small", "large").CanRegister, "can register");
	}

	private static void noMachineAtAll() {
		RecipePlan plan = RecipeAvailability.Plan(PRODUCTS, Array.Empty<string>(), _ => true, _ => true);
		Assert.Equal(false, plan.CanRegister, "can register");
	}

	private static void repeatedProductReportedOnce() {
		RecipePlan plan = RecipeAvailability.Plan(new[] { "water", "water" }, MACHINES, _ => false, _ => true);
		Assert.Equal(1, plan.MissingProducts.Count, "missing products");
	}

	private static void describesProductsAndMachines() {
		Assert.Equal("water, large", planWithout("water", "large").DescribeMissing(), "description");
	}

	private static RecipePlan planWithout(params string[] missing) =>
		RecipeAvailability.Plan(PRODUCTS, MACHINES, id => !missing.Contains(id), id => !missing.Contains(id));
}
