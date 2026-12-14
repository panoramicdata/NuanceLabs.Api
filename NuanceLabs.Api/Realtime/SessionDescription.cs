using System.Text.Json;
using System.Text.Json.Serialization;
using NuanceLabs.Api.Models;

namespace NuanceLabs.Api.Realtime;

/// <summary>What is running in the conversation, the <c>session</c> field of <see cref="SessionStartedEvent"/>.</summary>
/// <remarks>It does not include your prompt or your tools' full definitions, so keep your own copy of what you put in the token.</remarks>
public sealed class SessionDescription : NuanceLabsObject
{
	/// <summary>When the conversation will end (<c>expires_at</c>; sent as Unix seconds).</summary>
	[JsonPropertyName("expires_at")]
	public DateTimeOffset? ExpiresAt { get; init; }

	/// <summary>Your tool settings as the conversation uses them (<c>delegation</c>), unmodelled.</summary>
	[JsonPropertyName("delegation")]
	public JsonElement? Delegation { get; init; }

	/// <summary>The persona's own tools as the conversation uses them (<c>runtime_tools</c>), unmodelled.</summary>
	[JsonPropertyName("runtime_tools")]
	public JsonElement? RuntimeTools { get; init; }
}
