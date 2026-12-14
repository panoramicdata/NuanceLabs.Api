using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Conversations;

/// <summary>Your organization's active conversations (<c>GET conversations/active</c>); the list is not paged.</summary>
public sealed class ActiveConversations : NuanceLabsObject
{
	/// <summary>The active conversations, oldest first, ones still starting included (<c>items</c>).</summary>
	[JsonPropertyName("items")]
	public IReadOnlyList<ConversationState> Items { get; init; } = [];
}
