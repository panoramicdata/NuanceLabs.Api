using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Conversations;

/// <summary>The conversation is over (<c>ended</c>). Nothing follows.</summary>
public sealed class EndedSessionEvent : SessionEvent
{
	/// <summary>Why it ended (<c>reason</c>): <c>time_limit</c>, <c>policy_violation</c>, <c>age_check</c>, <c>close_requested</c>, <c>connection_lost</c> or another end.</summary>
	[JsonPropertyName("reason")]
	public string? Reason { get; init; }
}
