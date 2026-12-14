using System.Text.Json.Serialization;
using NuanceLabs.Api.Models.SessionTokens;

namespace NuanceLabs.Api.Realtime;

/// <summary>The <c>session</c> field of a <see cref="SessionUpdateCommand"/>.</summary>
public sealed class SessionUpdateOptions
{
	/// <summary>
	/// The tools the persona may call now (<c>delegation</c>): a <see cref="DelegationType.Responses"/> delegation whose
	/// <see cref="ResponsesSetup.Tools"/> lists every tool that should be available, each exactly as your server listed it
	/// in the token.
	/// </summary>
	[JsonPropertyName("delegation")]
	public DelegationSetup? Delegation { get; init; }
}
