using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Usage;

/// <summary>Your organization's credits today (UTC).</summary>
public sealed class CreditsToday : NuanceLabsObject
{
	/// <summary>Spent today, conversations still running included (<c>used</c>).</summary>
	[JsonPropertyName("used")]
	public long Used { get; init; }

	/// <summary>
	/// Today's allowance less what is spent (<c>remaining</c>); below zero when a conversation ran past it. Once it reaches
	/// zero, conversations draw on the credit balance; a new one answers 429 only when both are spent.
	/// </summary>
	[JsonPropertyName("remaining")]
	public long Remaining { get; init; }

	/// <summary>When the next day's allowance replaces what is left, UTC (<c>renews_at</c>).</summary>
	[JsonPropertyName("renews_at")]
	public DateTimeOffset? RenewsAt { get; init; }
}
