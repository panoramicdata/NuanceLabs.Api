using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.SessionTokens;

/// <summary>The persona's own tools, each turned on with <see langword="true"/> or off with <see langword="false"/>.</summary>
public sealed class RuntimeTools
{
	/// <summary>
	/// <c>stay_quiet</c>, on by default: the persona may choose to stay silent instead of answering every time the user stops
	/// talking.
	/// </summary>
	[JsonPropertyName("stay_quiet")]
	public bool? StayQuiet { get; init; }

	/// <summary><c>end_call</c>, off by default: the persona may end the call itself after saying goodbye.</summary>
	[JsonPropertyName("end_call")]
	public bool? EndCall { get; init; }

	/// <summary><c>call_time</c>, off by default: the persona may check how long the call has run and how much time is left.</summary>
	[JsonPropertyName("call_time")]
	public bool? CallTime { get; init; }
}
