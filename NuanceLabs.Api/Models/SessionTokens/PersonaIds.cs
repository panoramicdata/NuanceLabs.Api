namespace NuanceLabs.Api.Models.SessionTokens;

/// <summary>
/// The known values of <see cref="PersonalityChoice.PersonaId"/>. The property takes any string that matches its pattern,
/// since the set of personas can grow; an id Nuance does not offer is refused with <c>unknown_persona</c>.
/// </summary>
public static class PersonaIds
{
	/// <summary>The default persona.</summary>
	public const string Sam = "sam";

	/// <summary>The persona <c>sonia</c>.</summary>
	public const string Sonia = "sonia";

	/// <summary>The persona <c>mira</c>.</summary>
	public const string Mira = "mira";
}
