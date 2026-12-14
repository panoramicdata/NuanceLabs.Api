using System.Text.RegularExpressions;

namespace NuanceLabs.Api.Models;

/// <summary>
/// The hard constraints the OpenAPI description states for request fields, checked when a request model is built so a
/// mistake is an <see cref="ArgumentException"/> naming the property rather than a <c>422</c> after a round trip. Every check
/// passes <see langword="null"/> through, since every constrained field is optional.
/// </summary>
internal static class Constraints
{
	/// <summary>The value, which must match <paramref name="pattern"/> (anchored, with <c>\z</c> so a trailing newline fails).</summary>
	public static string? Matches(string? value, Regex pattern, string name, string requirement)
		=> value is null || pattern.IsMatch(value)
			? value
			: throw new ArgumentException($"{name} must be {requirement}.", name);

	/// <summary>The value, whose length must be from <paramref name="min"/> to <paramref name="max"/> characters.</summary>
	public static string? Length(string? value, int min, int max, string name)
		=> value is null || value.Length >= min && value.Length <= max
			? value
			: throw new ArgumentException($"{name} must be {min} to {max} characters long.", name);

	/// <summary>The value, which must be from <paramref name="min"/> to <paramref name="max"/> (a NaN is refused).</summary>
	public static double? Between(double? value, double min, double max, string name)
		=> value is null || value >= min && value <= max
			? value
			: throw new ArgumentOutOfRangeException(name, value, $"{name} must be from {min} to {max}.");

	/// <summary>The value, which must be greater than zero.</summary>
	public static int? Positive(int? value, string name)
		=> value is null or > 0
			? value
			: throw new ArgumentOutOfRangeException(name, value, $"{name} must be greater than zero.");
}
