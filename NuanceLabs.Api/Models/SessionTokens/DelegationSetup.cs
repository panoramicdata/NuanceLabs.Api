using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.SessionTokens;

/// <summary>Who does the work the persona hands off, and with which tools (<c>interface_setup.delegation</c>).</summary>
public sealed class DelegationSetup
{
	/// <summary>How the persona deals with what the user asks for (<c>type</c>). Left out, <see cref="DelegationType.Client"/>.</summary>
	[JsonPropertyName("type")]
	public DelegationType? Type { get; init; }

	/// <summary>The tools, for <see cref="DelegationType.Responses"/> (<c>responses</c>).</summary>
	[JsonPropertyName("responses")]
	public ResponsesSetup? Responses { get; init; }
}
