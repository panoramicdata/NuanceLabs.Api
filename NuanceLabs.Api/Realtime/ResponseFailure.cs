using System.Text.Json.Serialization;
using NuanceLabs.Api.Models;

namespace NuanceLabs.Api.Realtime;

/// <summary>Why a tool request failed, the <c>error</c> of a <c>response.failed</c> event's <c>response</c>.</summary>
public sealed class ResponseFailure : NuanceLabsObject
{
	/// <summary>
	/// The reason (<c>code</c>), such as <c>backend_unreachable</c>, <c>backend_capacity</c>, <c>backend_refused</c>,
	/// <c>too_many_steps</c> or <c>deadline</c>.
	/// </summary>
	[JsonPropertyName("code")]
	public string? Code { get; init; }
}
