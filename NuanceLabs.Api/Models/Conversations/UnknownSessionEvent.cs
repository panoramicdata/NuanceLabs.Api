using System.Text.Json;
using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Conversations;

/// <summary>An event whose type this library does not know, or whose fields did not have the shape its type promises.</summary>
public sealed class UnknownSessionEvent : SessionEvent
{
	/// <summary>Creates the event from its type, id and raw JSON.</summary>
	/// <param name="type">The event's <c>type</c> string (empty when it had none).</param>
	/// <param name="id">The event's <c>id</c> (0 when it had none).</param>
	/// <param name="raw">The event's JSON.</param>
	public UnknownSessionEvent(string type, long id, JsonElement raw)
	{
		Type = type;
		Id = id;
		Raw = raw;
	}

	/// <summary>The event's JSON, exactly as received.</summary>
	[JsonIgnore]
	public JsonElement Raw { get; }
}
