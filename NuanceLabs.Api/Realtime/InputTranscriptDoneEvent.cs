using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>session.input_transcript.done</c>: the full text of what the user said in one turn, sent when the persona starts
/// answering. Keep this, not the deltas, as the record of what the user said.
/// </summary>
/// <remarks>
/// The documentation does not name the field that holds the text, so it is not modelled: read it from
/// <see cref="Models.NuanceLabsObject.AdditionalProperties"/>. Card numbers, security codes, one-time codes and Social
/// Security numbers the user says aloud arrive as <c>[redacted]</c>.
/// </remarks>
public sealed class InputTranscriptDoneEvent : RealtimeEvent
{
	/// <summary>
	/// When this is a corrected version of an earlier turn, the <see cref="RealtimeEvent.EventId"/> of the event it replaces
	/// (<c>replaces_event_id</c>); replace the old text with this one.
	/// </summary>
	[JsonPropertyName("replaces_event_id")]
	public string? ReplacesEventId { get; init; }
}
