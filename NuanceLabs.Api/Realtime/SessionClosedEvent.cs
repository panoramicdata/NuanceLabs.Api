using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary><c>session.closed</c>: the last event. The conversation is over; leave the room.</summary>
public sealed class SessionClosedEvent : RealtimeEvent
{
	/// <summary>Why it ended (<c>reason</c>).</summary>
	[JsonPropertyName("reason")]
	public SessionCloseReason? Reason { get; init; }

	/// <summary>On <see cref="SessionCloseReason.Content"/> and <see cref="SessionCloseReason.AgeCheck"/>, the exact words to show your user (<c>message</c>).</summary>
	[JsonPropertyName("message")]
	public string? Message { get; init; }
}
