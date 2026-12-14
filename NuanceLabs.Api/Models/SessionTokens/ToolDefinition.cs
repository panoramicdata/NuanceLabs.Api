using System.Text.Json;
using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.SessionTokens;

/// <summary>A function of yours that the persona can decide to call.</summary>
public sealed class ToolDefinition
{
	/// <summary>The tool type (<c>type</c>); only <c>function</c> exists, and it is the default here.</summary>
	[JsonPropertyName("type")]
	public string Type { get; init; } = "function";

	/// <summary>The tool's name (<c>name</c>): letters, digits, <c>_</c> and <c>-</c>, up to 64 characters.</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>Tells the persona when to use the tool (<c>description</c>; up to 2,000 characters).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>A JSON Schema of the arguments the tool takes (<c>parameters</c>; up to 16,000 characters as compact JSON).</summary>
	[JsonPropertyName("parameters")]
	public JsonElement? Parameters { get; init; }

	/// <summary>Whether the persona must confirm with the user, or the tool gives a safety resource (<c>policy</c>).</summary>
	[JsonPropertyName("policy")]
	public ToolPolicy? Policy { get; init; }

	/// <summary>How the tool behaves, using the Model Context Protocol tool hints (<c>annotations</c>).</summary>
	[JsonPropertyName("annotations")]
	public ToolAnnotations? Annotations { get; init; }
}
