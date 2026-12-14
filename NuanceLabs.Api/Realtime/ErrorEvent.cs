using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>error</c>: something you sent was refused, or the conversation hit a problem. Most errors leave the conversation
/// running; an error in place of <c>session.started</c> means it was refused at the start.
/// </summary>
public sealed class ErrorEvent : RealtimeEvent
{
	/// <summary>What went wrong (<c>error</c>).</summary>
	[JsonPropertyName("error")]
	public ErrorInfo? Error { get; init; }
}
