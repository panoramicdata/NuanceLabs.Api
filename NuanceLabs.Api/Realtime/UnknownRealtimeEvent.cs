using System.Text.Json;
using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>An event whose type this library does not know, or whose fields did not have the shape its type promises.</summary>
public sealed class UnknownRealtimeEvent : RealtimeEvent
{
	/// <summary>Creates the event from its type and raw JSON.</summary>
	/// <param name="type">The event's <c>type</c> string (empty when it had none).</param>
	/// <param name="raw">The event's JSON.</param>
	public UnknownRealtimeEvent(string type, JsonElement raw)
	{
		Type = type;
		Raw = raw;
	}

	/// <summary>The event's JSON, exactly as received.</summary>
	[JsonIgnore]
	public JsonElement Raw { get; }
}
