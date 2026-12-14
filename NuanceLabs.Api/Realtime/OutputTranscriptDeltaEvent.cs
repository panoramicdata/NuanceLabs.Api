using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary><c>session.output_transcript.delta</c>: the persona's words, in pieces, as it says them.</summary>
public sealed class OutputTranscriptDeltaEvent : TranscriptDeltaEvent
{
	/// <summary>When the words start, in milliseconds (<c>start_ms</c>).</summary>
	[JsonPropertyName("start_ms")]
	public long? StartMs { get; init; }

	/// <summary>When the words end, in milliseconds (<c>end_ms</c>).</summary>
	[JsonPropertyName("end_ms")]
	public long? EndMs { get; init; }
}
