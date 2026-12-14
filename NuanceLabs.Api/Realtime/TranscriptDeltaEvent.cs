using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// What <c>session.input_transcript.delta</c> and <c>session.output_transcript.delta</c> share: a few words, as they are
/// heard or spoken. Join the deltas in order; they include their own spaces.
/// </summary>
public abstract class TranscriptDeltaEvent : RealtimeEvent
{
	/// <summary>The words (<c>delta</c>).</summary>
	[JsonPropertyName("delta")]
	public string? Delta { get; init; }
}
