using System.Text.Json.Serialization;
using NuanceLabs.Api.Models;
using NuanceLabs.Api.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// An event the persona sends your page over the data channel of the conversation's LiveKit room (topic
/// <see cref="RealtimeProtocol.DataTopic"/>, or <see cref="RealtimeProtocol.ClockSyncTopic"/> for the clock ping). Read one
/// with <see cref="RealtimeEvents.Read(string)"/>.
/// </summary>
/// <remarks>
/// <para>
/// These models describe the data-channel protocol only. Joining the LiveKit room and moving the packets is the caller's job.
/// </para>
/// <para>
/// An event of a type this library does not know reads as <see cref="UnknownRealtimeEvent"/>, and a field it does not model
/// is kept in <see cref="NuanceLabsObject.AdditionalProperties"/>, so a new event or field never fails a read.
/// </para>
/// </remarks>
[JsonConverter(typeof(RealtimeEventConverter))]
public abstract class RealtimeEvent : NuanceLabsObject
{
	/// <summary>The event's type (<c>type</c>), such as <c>session.started</c>.</summary>
	[JsonPropertyName("type")]
	public string Type { get; init; } = string.Empty;

	/// <summary>
	/// The event's id (<c>event_id</c>), such as <c>evt_88</c>, when it has one. An <see cref="ErrorEvent"/> carries the
	/// <see cref="RealtimeCommand.EventId"/> of the command it answers in its <see cref="ErrorInfo.ClientEventId"/>.
	/// </summary>
	[JsonPropertyName("event_id")]
	public string? EventId { get; init; }
}
