using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Conversations;

/// <summary>Where a conversation stands after it was abandoned (<c>POST conversation/{id}/abandon</c>).</summary>
public sealed class QueueState : NuanceLabsObject
{
	/// <summary>Where the conversation is in its life (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public ConversationStatus Status { get; init; }

	/// <summary>Time left in a connected conversation, when it has a time limit (<c>seconds_remaining</c>).</summary>
	[JsonPropertyName("seconds_remaining")]
	public int? SecondsRemaining { get; init; }
}
