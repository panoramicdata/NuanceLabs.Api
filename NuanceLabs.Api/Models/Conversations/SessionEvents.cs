using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Conversations;

/// <summary>A conversation's events after the request's <c>after</c> (<c>GET conversation/{id}/events</c>).</summary>
public sealed class SessionEvents : NuanceLabsObject
{
	/// <summary>
	/// The events, oldest first, each with an increasing id (<c>events</c>); empty when nothing happened while the request was
	/// held (up to 20 seconds). Ask again with the same <c>after</c> when it is empty.
	/// </summary>
	[JsonPropertyName("events")]
	public IReadOnlyList<SessionEvent> Events { get; init; } = [];
}
