using System.Text.RegularExpressions;

namespace NuanceLabs.Api.Models;

/// <summary>The patterns of the OpenAPI description, anchored with <c>\A</c> and <c>\z</c> (not <c>$</c>, which accepts a trailing newline).</summary>
internal static partial class Patterns
{
	/// <summary><c>end_user_id</c>: letters, digits and <c>_ . : -</c>, 1 to 128 characters.</summary>
	[GeneratedRegex(@"\A[A-Za-z0-9_.:\-]{1,128}\z")]
	public static partial Regex EndUserId();

	/// <summary><c>persona_id</c>: a lower-case slug of 1 to 64 characters.</summary>
	[GeneratedRegex(@"\A[a-z0-9][a-z0-9_-]{0,63}\z")]
	public static partial Regex PersonaId();

	/// <summary><c>end_user_region</c>: an ISO 3166 country or subdivision code such as <c>FR</c> or <c>US-WA</c>.</summary>
	[GeneratedRegex(@"\A[A-Z]{2}(-[A-Z0-9]{1,3})?\z")]
	public static partial Regex EndUserRegion();
}
