using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>The <c>response</c> field of a <see cref="ResponseCreateCommand"/>.</summary>
public sealed class ResponseCreateOptions
{
	/// <summary>
	/// What the persona should do in this reply (<c>instructions</c>; up to 2,000 characters). It tells the persona what to
	/// do, not the exact words to say: the persona puts it in its own words.
	/// </summary>
	[JsonPropertyName("instructions")]
	public string? Instructions { get; init; }
}
