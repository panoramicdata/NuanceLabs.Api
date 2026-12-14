using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.SessionTokens;

/// <summary>
/// What the conversation the token creates will be, and who it is for (<c>POST session-tokens</c>). Send
/// <see cref="EndUserId"/> with every token; leave the other fields out for the defaults. Everything here is fixed for the
/// conversation the token creates.
/// </summary>
/// <remarks>
/// The documented constraints are checked when a property is set: an invalid value raises an
/// <see cref="ArgumentException"/> naming the property, and nothing is sent.
/// </remarks>
public sealed class CreateSessionTokenRequest
{
	/// <summary>Who the persona is in the conversation (<c>personality</c>). Left out, the default personality.</summary>
	[JsonPropertyName("personality")]
	public PersonalityChoice? Personality { get; init; }

	/// <summary>
	/// Your own id for the person the conversation is for (<c>end_user_id</c>), such as a hash of your user id; never an email
	/// address or a name. Letters, digits and <c>_ . : -</c>, 1 to 128 characters. Repeated policy violations then pause new
	/// conversations for this person only; without it they pause them for all your organization's conversations without one.
	/// </summary>
	[JsonPropertyName("end_user_id")]
	public string? EndUserId
	{
		get;
		init => field = Constraints.Matches(value, Patterns.EndUserId(), nameof(EndUserId), "1 to 128 letters, digits or the characters _ . : - (never an email address or a name)");
	}

	/// <summary>The interface (<c>interface</c>). <c>nuance_live</c>, the default, so you can leave it out.</summary>
	[JsonPropertyName("interface")]
	public string? Interface { get; init; }

	/// <summary>A Nuance Live session's own settings (<c>interface_setup</c>).</summary>
	[JsonPropertyName("interface_setup")]
	public InterfaceSetup? InterfaceSetup { get; init; }

	/// <summary>
	/// How much the persona's face and head move, from 0 to 2 (<c>expressiveness</c>): lower is calmer, higher more
	/// expressive. Left out, 1, the persona's own tuned level.
	/// </summary>
	[JsonPropertyName("expressiveness")]
	public double? Expressiveness
	{
		get;
		init => field = Constraints.Between(value, 0, 2, nameof(Expressiveness));
	}
}
