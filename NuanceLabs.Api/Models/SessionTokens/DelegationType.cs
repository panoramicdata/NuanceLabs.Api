using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.SessionTokens;

/// <summary>Who does the work the persona hands off (<c>interface_setup.delegation.type</c>).</summary>
public enum DelegationType
{
	/// <summary>A type this library does not know.</summary>
	Unknown = 0,

	/// <summary>The persona has none of your tools; your page decides what to do (the default).</summary>
	[JsonStringEnumMemberName("client")]
	Client,

	/// <summary>The persona calls your tools itself, listed in <see cref="DelegationSetup.Responses"/>.</summary>
	[JsonStringEnumMemberName("responses")]
	Responses,

	/// <summary>No tools of yours at all.</summary>
	[JsonStringEnumMemberName("none")]
	None
}
