using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.SessionTokens;

/// <summary>
/// How a tool behaves, using the tool hints of the Model Context Protocol. Nuance uses them to avoid doing an action twice:
/// a tool marked <see cref="DestructiveHint"/> is called at most once per user request with the same arguments.
/// </summary>
public sealed class ToolAnnotations
{
	/// <summary>Mark a tool that sends a message, makes a booking, takes a payment or posts something publicly (<c>destructiveHint</c>).</summary>
	[JsonPropertyName("destructiveHint")]
	public bool? DestructiveHint { get; init; }

	/// <summary>The tool only reads (<c>readOnlyHint</c>); it can be called again.</summary>
	[JsonPropertyName("readOnlyHint")]
	public bool? ReadOnlyHint { get; init; }

	/// <summary>Calling the tool again with the same arguments has no further effect (<c>idempotentHint</c>); it can be called again.</summary>
	[JsonPropertyName("idempotentHint")]
	public bool? IdempotentHint { get; init; }
}
