using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Usage;

/// <summary>What your organization's API keys may use.</summary>
public sealed class ApiLimits : NuanceLabsObject
{
	/// <summary>Conversations your API keys may hold active at once, ones still starting included (<c>concurrent_sessions</c>).</summary>
	[JsonPropertyName("concurrent_sessions")]
	public int ConcurrentSessions { get; init; }

	/// <summary>Credits your API keys may spend in a UTC day (<c>daily_credits</c>). Unspent credits do not carry over.</summary>
	[JsonPropertyName("daily_credits")]
	public long DailyCredits { get; init; }

	/// <summary>Live API keys your organization may hold at once (<c>api_keys</c>).</summary>
	[JsonPropertyName("api_keys")]
	public int ApiKeys { get; init; }

	/// <summary>
	/// Conversations your API keys may start in any hour, ended ones included, and session tokens they may mint in any hour
	/// (<c>hourly_conversations</c>). Past it, a create or a mint answers 429 <c>start_limit</c>.
	/// </summary>
	[JsonPropertyName("hourly_conversations")]
	public int HourlyConversations { get; init; }
}
