using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Usage;

/// <summary>
/// What your organization's API keys may use, and have used today (<c>GET usage</c>). Check it before starting a conversation
/// to avoid a 409 or 429.
/// </summary>
public sealed class UsageReport : NuanceLabsObject
{
	/// <summary>Your organization's limits (<c>limits</c>).</summary>
	[JsonPropertyName("limits")]
	public ApiLimits? Limits { get; init; }

	/// <summary>Today's credits, UTC (<c>credits</c>).</summary>
	[JsonPropertyName("credits")]
	public CreditsToday? Credits { get; init; }

	/// <summary>
	/// Credits added to your account beyond each day's, which last until spent and are used once today's are
	/// (<c>credit_balance</c>). 0 when there are none.
	/// </summary>
	[JsonPropertyName("credit_balance")]
	public long CreditBalance { get; init; }

	/// <summary>
	/// What your API keys can spend now (<c>available_credits</c>): today's credits left plus your credit balance. A
	/// conversation starts while this is above zero.
	/// </summary>
	[JsonPropertyName("available_credits")]
	public long AvailableCredits { get; init; }

	/// <summary>
	/// Conversations your API keys hold active now, ones still starting included (<c>active_sessions</c>). A new one answers
	/// 409 once this reaches <see cref="ApiLimits.ConcurrentSessions"/>.
	/// </summary>
	[JsonPropertyName("active_sessions")]
	public int ActiveSessions { get; init; }
}
