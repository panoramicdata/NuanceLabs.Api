using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>response.event</c>: one event about a tool request, such as a tool call to run. Every event of a request after its
/// <see cref="DelegationCreatedEvent"/> arrives wrapped in one of these.
/// </summary>
/// <remarks>
/// Each <c>response.output_item.done</c> whose item is a <c>function_call</c> is one tool call. Once the round's
/// <c>response.completed</c> has arrived and every call has a result, send one <see cref="ResponseItemCreateCommand"/> per
/// call, then one <see cref="ResponseCreateCommand"/>.
/// </remarks>
public sealed class ResponseEvent : RealtimeEvent
{
	/// <summary>The request this event belongs to (<c>delegation_id</c>), the <see cref="DelegationInfo.Id"/> of its <see cref="DelegationCreatedEvent"/>.</summary>
	[JsonPropertyName("delegation_id")]
	public string? DelegationId { get; init; }

	/// <summary>The event itself (<c>event</c>).</summary>
	[JsonPropertyName("event")]
	public ResponseEventPayload? Event { get; init; }
}
