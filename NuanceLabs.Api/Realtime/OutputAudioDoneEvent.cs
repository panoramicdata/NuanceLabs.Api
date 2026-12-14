using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>session.output_audio.done</c>: the persona finished speaking a reply. Wait for it before acting on something the
/// persona said, such as hanging up after its goodbye: it is the only reliable sign that the persona has finished talking.
/// </summary>
public sealed class OutputAudioDoneEvent : RealtimeEvent
{
	/// <summary>Why the reply ended (<c>reason</c>).</summary>
	[JsonPropertyName("reason")]
	public OutputAudioDoneReason? Reason { get; init; }
}
