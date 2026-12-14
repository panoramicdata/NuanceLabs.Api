using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>message.part</c>: one piece of an event too large for one packet (<see cref="RealtimeProtocol.MaxReceivedPacketBytes"/>).
/// Join the <see cref="Text"/> of the parts in <see cref="Index"/> order and parse the result as the event; a
/// <see cref="MessagePartReassembler"/> does this.
/// </summary>
public sealed class MessagePartEvent : RealtimeEvent
{
	/// <summary>The id of the event the parts make up, such as <c>evt_41</c> (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>This part's position, from 0 (<c>index</c>).</summary>
	[JsonPropertyName("index")]
	public int Index { get; init; }

	/// <summary>How many parts there are (<c>count</c>); the last part has index <c>count - 1</c>.</summary>
	[JsonPropertyName("count")]
	public int Count { get; init; }

	/// <summary>This part's piece of the event's JSON text (<c>text</c>).</summary>
	[JsonPropertyName("text")]
	public string? Text { get; init; }
}
