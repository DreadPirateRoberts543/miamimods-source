using System.Collections.Generic;
using System.Linq;
using MiamiGraphics.Core.Services.Vegetation.Contract;

namespace MiamiGraphics.Core.Services.Vegetation.Build;

public sealed class VegetationPlan
{
	public VegProject Project { get; set; }

	public string Signature { get; set; }

	public VegLooks Looks { get; set; }

	public IReadOnlyList<VegJob> Jobs { get; set; }

	public IReadOnlyList<VegJob> Missing { get; set; }

	public bool IsEmpty => Jobs.Count == 0;

	public IReadOnlyDictionary<string, int> PartCounts => VegParts.All.ToDictionary((string p) => p, (string p) => Enumerable.Count(Jobs, (VegJob j) => j.Parts.Contains(p)));
}
