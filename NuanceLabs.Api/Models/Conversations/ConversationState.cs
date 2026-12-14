using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Conversations;

/// <summary>
/// Where one of your conversations stands, as the server routes return it (<c>GET conversations/active</c>,
/// <c>POST conversation/{id}/end</c>).
/// </summary>
public sealed class ConversationState : ConversationBase
{
	/// <summary>
	/// When the persona started it, UTC (<c>started_at</c>); <see langword="null"/> while it waits or joins, and for one that
	/// ended without running.
	/// </summary>
	[JsonPropertyName("started_at")]
	public DateTimeOffset? StartedAt { get; init; }
}
