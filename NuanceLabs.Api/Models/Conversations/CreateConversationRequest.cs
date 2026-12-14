using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Conversations;

/// <summary>
/// The conversation to create (<c>POST conversation</c>). Every field is optional; send <c>new()</c> for the defaults. The
/// persona and what it runs with were fixed when your server minted the session token.
/// </summary>
/// <remarks>
/// The documented constraints are checked when a property is set: an invalid value raises an
/// <see cref="ArgumentException"/> naming the property, and nothing is sent.
/// </remarks>
public sealed class CreateConversationRequest
{
	/// <summary>The person's IANA time zone, such as <c>Europe/London</c>, so the persona knows their local time (<c>timezone</c>).</summary>
	[JsonPropertyName("timezone")]
	public string? Timezone { get; init; }

	/// <summary>
	/// The longest the conversation may run, in seconds (<c>max_session_seconds</c>); greater than zero. Held to the service's
	/// maximum (60 minutes), which is also what it runs for when you leave this out; longer than that is refused with
	/// <c>session_too_long</c>. The <c>started</c> event's <c>seconds_remaining</c> says the limit it runs with.
	/// </summary>
	[JsonPropertyName("max_session_seconds")]
	public int? MaxSessionSeconds
	{
		get;
		init => field = Constraints.Positive(value, nameof(MaxSessionSeconds));
	}

	/// <summary>
	/// Where the person on the call is, as an ISO 3166 country or subdivision code such as <c>FR</c> or <c>US-WA</c>
	/// (<c>end_user_region</c>; two capital letters, optionally a hyphen and 1 to 3 capital letters or digits), when your
	/// server creates the call for them; the service may use it to run the call nearer them.
	/// </summary>
	[JsonPropertyName("end_user_region")]
	public string? EndUserRegion
	{
		get;
		init => field = Constraints.Matches(value, Patterns.EndUserRegion(), nameof(EndUserRegion), "an ISO 3166 country or subdivision code such as FR or US-WA");
	}
}
