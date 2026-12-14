using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>session.update</c>: changes which of your tools the persona may call. You can only choose among the tools you listed
/// when you created the token, not add new ones; anything else is refused with <c>immutable_field_update</c>. You get
/// <see cref="SessionUpdatedEvent"/> back. It must fit in one packet and is never sent as a text stream.
/// </summary>
public sealed class SessionUpdateCommand() : RealtimeCommand("session.update")
{
	/// <summary>The new settings (<c>session</c>).</summary>
	[JsonPropertyName("session")]
	public SessionUpdateOptions? Session { get; init; }
}
