using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.SessionTokens;

/// <summary>
/// What you settle about a Nuance Live session (<c>interface_setup</c>). Any other key is refused by the service with a
/// <c>422</c> <c>interface_setup</c>.
/// </summary>
public sealed class InterfaceSetup
{
	/// <summary>Who does the work the persona hands off, and with which tools (<c>delegation</c>).</summary>
	[JsonPropertyName("delegation")]
	public DelegationSetup? Delegation { get; init; }

	/// <summary>The user's camera (<c>video</c>).</summary>
	[JsonPropertyName("video")]
	public VideoSetup? Video { get; init; }

	/// <summary>The persona's own tools (<c>runtime_tools</c>).</summary>
	[JsonPropertyName("runtime_tools")]
	public RuntimeTools? RuntimeTools { get; init; }
}
