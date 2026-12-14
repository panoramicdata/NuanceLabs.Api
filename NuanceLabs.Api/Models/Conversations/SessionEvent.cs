using System.Text.Json.Serialization;
using NuanceLabs.Api.Serialization;

namespace NuanceLabs.Api.Models.Conversations;

/// <summary>
/// An event of the polling route (<c>GET conversation/{id}/events</c>): <see cref="QueuedSessionEvent"/>,
/// <see cref="PreparingSessionEvent"/>, <see cref="AdmittedSessionEvent"/>, <see cref="StartedSessionEvent"/> or
/// <see cref="EndedSessionEvent"/>. An event of any other type reads as <see cref="UnknownSessionEvent"/>, so a new type never
/// fails a poll; still pass its <see cref="Id"/> as the next <c>after</c>.
/// </summary>
/// <remarks>
/// These are the events of the HTTP route only. The events of the room's data channel are in the
/// <c>NuanceLabs.Api.Realtime</c> namespace.
/// </remarks>
[JsonConverter(typeof(SessionEventConverter))]
public abstract class SessionEvent : NuanceLabsObject
{
	/// <summary>The event's type (<c>type</c>), such as <c>admitted</c>.</summary>
	[JsonPropertyName("type")]
	public string Type { get; init; } = string.Empty;

	/// <summary>
	/// The event's id (<c>id</c>), an increasing integer that can be very large. Pass the largest one you have seen as the next
	/// <c>after</c>.
	/// </summary>
	[JsonPropertyName("id")]
	public long Id { get; init; }
}
