using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.SessionTokens;

/// <summary>Who the AI persona is in a conversation, fixed for its whole life.</summary>
/// <remarks>The documented constraints are checked when a property is set: an invalid value raises an <see cref="ArgumentException"/>.</remarks>
public sealed class PersonalityChoice
{
	/// <summary>
	/// Your own prompt, in plain text (<c>system_prompt</c>; 1 to 64,000 characters): who the persona is, where it works, what
	/// it knows about the person and the situation. Give the persona a name in it: it has none otherwise.
	/// </summary>
	[JsonPropertyName("system_prompt")]
	public string? SystemPrompt
	{
		get;
		init => field = Constraints.Length(value, 1, 64000, nameof(SystemPrompt));
	}

	/// <summary>
	/// Who the persona looks and sounds like (<c>persona_id</c>): any lower-case slug of 1 to 64 letters, digits, <c>_</c> or
	/// <c>-</c> that starts with a letter or digit. <see cref="PersonaIds"/> has the known ones (<c>sam</c>, <c>sonia</c>,
	/// <c>mira</c>). Left out, <c>sam</c>; an id Nuance does not offer is refused with a <c>400</c>.
	/// </summary>
	[JsonPropertyName("persona_id")]
	public string? PersonaId
	{
		get;
		init => field = Constraints.Matches(value, Patterns.PersonaId(), nameof(PersonaId), "a lower-case slug of 1 to 64 letters, digits, '_' or '-' that starts with a letter or digit");
	}
}
