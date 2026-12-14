using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Conversations;

/// <summary>A conversation, as the session routes return it (<c>POST conversation</c>, <c>GET conversation/{id}</c>).</summary>
public sealed class Conversation : ConversationBase
{
	/// <summary>When its status last changed, UTC (<c>updated_at</c>).</summary>
	[JsonPropertyName("updated_at")]
	public DateTimeOffset? UpdatedAt { get; init; }
}
