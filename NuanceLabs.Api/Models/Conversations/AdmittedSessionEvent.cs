using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Conversations;

/// <summary>The conversation's room is ready: join it (<c>admitted</c>). Joining the LiveKit room is the caller's job.</summary>
public sealed class AdmittedSessionEvent : SessionEvent
{
	/// <summary>The LiveKit server to join (<c>livekit_url</c>).</summary>
	[JsonPropertyName("livekit_url")]
	public string? LivekitUrl { get; init; }

	/// <summary>The participant token to join it with (<c>token</c>). Treat it as a secret.</summary>
	[JsonPropertyName("token")]
	public string? Token { get; init; }
}
