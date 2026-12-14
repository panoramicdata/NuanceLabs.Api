using System.Text.Json;
using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// An event your page sends the persona over the data channel of the conversation's LiveKit room, as the JSON from
/// <see cref="ToJson"/> in UTF-8, reliably, on the topic <see cref="RealtimeProtocol.DataTopic"/> (the
/// <see cref="ClockSyncPongCommand"/> on <see cref="RealtimeProtocol.ClockSyncTopic"/>).
/// </summary>
/// <remarks>
/// <para>
/// These models describe the data-channel protocol only. Joining the LiveKit room and publishing the packet is the caller's
/// job. Send nothing before <see cref="SessionStartedEvent"/> arrives: an earlier event can be lost, with no error.
/// </para>
/// <para>
/// A packet may carry up to <see cref="RealtimeProtocol.MaxSentPacketBytes"/> bytes; a larger event goes as a LiveKit text
/// stream on the same topic. A refused command gets an <see cref="ErrorEvent"/> carrying its <see cref="EventId"/>.
/// </para>
/// </remarks>
public abstract class RealtimeCommand
{
	private protected RealtimeCommand(string type) => Type = type;

	/// <summary>The command's type (<c>type</c>), such as <c>response.create</c>.</summary>
	[JsonPropertyName("type")]
	[JsonPropertyOrder(-2)]
	public string Type { get; }

	/// <summary>
	/// An id of your choosing (<c>event_id</c>; up to 512 characters), which an <see cref="ErrorEvent"/> for this command
	/// repeats in <see cref="ErrorInfo.ClientEventId"/>. Optional.
	/// </summary>
	[JsonPropertyName("event_id")]
	[JsonPropertyOrder(-1)]
	public string? EventId { get; init; }

	/// <summary>The command as JSON text.</summary>
	/// <returns>The JSON to send.</returns>
	public string ToJson() => JsonSerializer.Serialize(this, GetType(), NuanceLabsJson.Options);

	/// <summary>The command as UTF-8 JSON, the bytes of the data packet.</summary>
	/// <returns>The bytes to send.</returns>
	public byte[] ToUtf8Json() => JsonSerializer.SerializeToUtf8Bytes(this, GetType(), NuanceLabsJson.Options);
}
