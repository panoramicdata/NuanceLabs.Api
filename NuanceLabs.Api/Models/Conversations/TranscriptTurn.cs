using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Conversations;

/// <summary>One speaker's stretch of speech in a transcript.</summary>
public sealed class TranscriptTurn : NuanceLabsObject
{
	/// <summary>Who spoke: <c>user</c> for the person, <c>assistant</c> for the persona (<c>role</c>).</summary>
	[JsonPropertyName("role")]
	public string? Role { get; init; }

	/// <summary>What they said (<c>content</c>).</summary>
	[JsonPropertyName("content")]
	public string? Content { get; init; }

	/// <summary>When the turn starts, in seconds from the start of the conversation's recording (<c>start</c>).</summary>
	[JsonPropertyName("start")]
	public double Start { get; init; }

	/// <summary>When the turn ends, in seconds from the start of the conversation's recording (<c>end</c>).</summary>
	[JsonPropertyName("end")]
	public double End { get; init; }

	/// <summary>The turn's words in order, each with its time (<c>words</c>).</summary>
	[JsonPropertyName("words")]
	public IReadOnlyList<TimedWord> Words { get; init; } = [];
}
