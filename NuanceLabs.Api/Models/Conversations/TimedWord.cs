using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Conversations;

/// <summary>One word of a transcript turn.</summary>
public sealed class TimedWord : NuanceLabsObject
{
	/// <summary>The word, as it appears in the turn's <see cref="TranscriptTurn.Content"/> (<c>text</c>).</summary>
	[JsonPropertyName("text")]
	public string? Text { get; init; }

	/// <summary>Where the word starts in the turn's content, as a character index (<c>offset</c>).</summary>
	[JsonPropertyName("offset")]
	public int Offset { get; init; }

	/// <summary>When the word starts, in seconds from the start of the conversation's recording (<c>start</c>).</summary>
	[JsonPropertyName("start")]
	public double Start { get; init; }

	/// <summary>When the word ends, in seconds from the start of the conversation's recording (<c>end</c>).</summary>
	[JsonPropertyName("end")]
	public double End { get; init; }
}
