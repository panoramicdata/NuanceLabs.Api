using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>session.started</c>: the conversation is live and the persona can hear the user's microphone. Send nothing before it
/// arrives; an earlier event can be lost with no error.
/// </summary>
public sealed class SessionStartedEvent : RealtimeEvent
{
	/// <summary>What is running (<c>session</c>).</summary>
	[JsonPropertyName("session")]
	public SessionDescription? Session { get; init; }
}
