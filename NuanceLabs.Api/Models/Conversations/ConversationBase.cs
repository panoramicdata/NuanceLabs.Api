using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Conversations;

/// <summary>What a conversation's two read models share: its id, its status and when it was created.</summary>
public abstract class ConversationBase : NuanceLabsObject
{
	/// <summary>The conversation's id (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public Guid Id { get; init; }

	/// <summary>Where the conversation is in its life (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public ConversationStatus Status { get; init; }

	/// <summary>When it was created, UTC (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }
}
