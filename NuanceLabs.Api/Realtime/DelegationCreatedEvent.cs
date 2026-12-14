using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>session.delegation.created</c>: the persona took on a request for your tools or your page. The request includes only an
/// id, not what the user asked for.
/// </summary>
public sealed class DelegationCreatedEvent : RealtimeEvent
{
	/// <summary>The request (<c>delegation</c>).</summary>
	[JsonPropertyName("delegation")]
	public DelegationInfo? Delegation { get; init; }
}
