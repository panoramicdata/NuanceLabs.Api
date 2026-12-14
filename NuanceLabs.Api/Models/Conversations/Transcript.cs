using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Conversations;

/// <summary>A conversation's transcript (<c>GET conversation/{id}/transcript</c>).</summary>
public sealed class Transcript : NuanceLabsObject
{
	/// <summary>What was said, oldest first: one turn per stretch of one speaker's speech (<c>turns</c>).</summary>
	[JsonPropertyName("turns")]
	public IReadOnlyList<TranscriptTurn> Turns { get; init; } = [];
}
