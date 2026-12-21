using System.Reflection;

namespace Sandbox.Architecture.Tests;

public sealed class LayerTests
{
	private const string Product = "Sandbox";

	public static TheoryData<string, string[]> AllowedReferences => new()
	{
		{ "Domain", [] },
		{ "Contracts", [] },
		{ "Application", ["Domain", "Contracts"] },
		{ "Infrastructure", ["Application", "Domain"] },
		{ "Host", ["Application", "Infrastructure", "Contracts", "Domain"] },
	};

	public static TheoryData<string> Layers => ["Domain", "Contracts", "Application", "Infrastructure", "Host"];

	[Theory]
	[MemberData(nameof(AllowedReferences))]
	public void References_OfEachLayer_StayInsideTheDependencyRule(string layer, string[] allowed)
	{
		var references = Load(layer).GetReferencedAssemblies()
			.Select(reference => reference.Name ?? string.Empty)
			.Where(name => name.StartsWith(Product + ".", StringComparison.Ordinal))
			.Select(name => name[(Product.Length + 1)..]);

		var forbidden = references.Except(allowed, StringComparer.Ordinal);

		Assert.Empty(forbidden);
	}

	[Theory]
	[MemberData(nameof(Layers))]
	public void Namespaces_OfEachLayer_AvoidCatchAllFolders(string layer)
	{
		string[] catchAll = ["Helpers", "Utils", "Utilities", "Misc", "Shared"];

		var offenders = Load(layer).GetTypes()
			.Select(type => type.Namespace ?? string.Empty)
			.Where(ns => ns.Split('.').Intersect(catchAll, StringComparer.Ordinal).Any())
			.Distinct(StringComparer.Ordinal);

		Assert.Empty(offenders);
	}

	private static Assembly Load(string layer) => Assembly.Load($"{Product}.{layer}");
}
