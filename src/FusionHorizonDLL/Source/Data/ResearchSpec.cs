using System.Collections.Generic;
using Mafi;
using Mafi.Core.Entities.Static;
using Mafi.Core.Factory.Machines;
using Mafi.Core.Factory.Recipes;
using Mafi.Core.Products;
using Mafi.Core.Research;

namespace FusionHorizon.Data;

/// <summary>
/// One research node as plain data, by prototype ID, so that <see cref="ResearchData"/> can leave out
/// what was not registered.
/// </summary>
internal sealed class ResearchSpec {

	public ResearchNodeProto.ID Id { get; }

	public string Name { get; }

	public string Description { get; }

	/// <summary>Research cost in months of a research lab, as in the vanilla research tree.</summary>
	public int CostMonths { get; set; }

	/// <summary>Position on the research screen.</summary>
	public Vector2i GridPosition { get; set; }

	/// <summary>Product whose icon the node shows.</summary>
	public ProductProto.ID Icon { get; set; }

	/// <summary>Research that must all be done first.</summary>
	public List<ResearchNodeProto.ID> Parents { get; } = new();

	public List<ProductProto.ID> Products { get; } = new();

	public List<RecipeProto.ID> Recipes { get; } = new();

	public List<MachineProto.ID> Machines { get; } = new();

	public List<StaticEntityProto.ID> Reactors { get; } = new();

	public ResearchSpec(ResearchNodeProto.ID id, string name, string description) {
		Id = id;
		Name = name;
		Description = description;
	}
}
