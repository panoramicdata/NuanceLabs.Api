using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>info</c>: a notice, not an error. One is <c>delegation_cancelled</c>: the persona started on a request for your tools
/// but dropped it before calling any.
/// </summary>
public sealed class InfoEvent : RealtimeEvent
{
	/// <summary>The notice's code (<c>code</c>).</summary>
	[JsonPropertyName("code")]
	public string? Code { get; init; }

	/// <summary>The notice's message (<c>message</c>).</summary>
	[JsonPropertyName("message")]
	public string? Message { get; init; }
}
