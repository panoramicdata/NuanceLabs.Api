using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Conversations;

/// <summary>
/// Waiting for a slot (<c>queued</c>). A conversation started with an API key or a session token never waits in a queue, so
/// it never gets this event.
/// </summary>
public sealed class QueuedSessionEvent : SessionEvent
{
	/// <summary>Its place in the queue, where 0 is next (<c>position</c>).</summary>
	[JsonPropertyName("position")]
	public int? Position { get; init; }

	/// <summary>Roughly how long until it is admitted, when known (<c>estimated_wait_seconds</c>).</summary>
	[JsonPropertyName("estimated_wait_seconds")]
	public int? EstimatedWaitSeconds { get; init; }
}
