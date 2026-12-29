using System.Collections.Generic;
using Mafi.Core.Factory.Machines;
using Mafi.Core.Factory.Recipes;
using Mafi.Core.Products;

namespace FusionHorizon.Data;

/// <summary>
/// One recipe as plain data, by prototype ID, so that <see cref="RecipesData"/> can check that every
/// prototype exists before it touches the game's recipe builder.
/// </summary>
internal sealed class RecipeSpec {

	public RecipeProto.ID Id { get; }

	/// <summary>English text, or null for a recipe that never had one.</summary>
	public string? Description { get; }

	public IngredientList Inputs { get; } = new();

	/// <summary>Empty for a recipe that only disposes of its input.</summary>
	public IngredientList Outputs { get; } = new();

	public MachineList Machines { get; } = new();

	public RecipeSpec(RecipeProto.ID id, string? description = null) {
		Id = id;
		Description = description;
	}
}

/// <summary>
/// A product and its quantity per cycle. <see cref="Port"/> is the letter of the machine port it must
/// use, or null to let the game accept it at any port of the right kind.
/// </summary>
internal sealed class Ingredient {

	public ProductProto.ID Product { get; }

	public int Quantity { get; }

	public string? Port { get; }

	public Ingredient(ProductProto.ID product, int quantity, string? port) {
		Product = product;
		Quantity = quantity;
		Port = port;
	}
}

/// <summary>A machine that runs the recipe, its cycle time, and how many cycles it does at once.</summary>
internal sealed class MachineBinding {

	public MachineProto.ID Machine { get; }

	public int Seconds { get; }

	public int Multiplier { get; }

	public MachineBinding(MachineProto.ID machine, int seconds, int multiplier) {
		Machine = machine;
		Seconds = seconds;
		Multiplier = multiplier;
	}
}

/// <summary>Lets a recipe be written as <c>{ product, quantity, "port" }</c>.</summary>
internal sealed class IngredientList : List<Ingredient> {
	public void Add(ProductProto.ID product, int quantity, string? port = null) => Add(new Ingredient(product, quantity, port));
}

/// <summary>Lets a binding be written as <c>{ machine, seconds, multiplier }</c>.</summary>
internal sealed class MachineList : List<MachineBinding> {
	public void Add(MachineProto.ID machine, int seconds, int multiplier = 1) => Add(new MachineBinding(machine, seconds, multiplier));
}
