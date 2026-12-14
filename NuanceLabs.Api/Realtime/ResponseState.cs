using System.Text.Json.Serialization;
using NuanceLabs.Api.Models;

namespace NuanceLabs.Api.Realtime;

/// <summary>A round of a tool request: the <c>response</c> of a nested <c>response.created</c>, <c>response.completed</c> or <c>response.failed</c> event.</summary>
public sealed class ResponseState : NuanceLabsObject
{
	/// <summary>The round's id, such as <c>resp_1</c> (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The round's status (<c>status</c>), such as <c>in_progress</c>, <c>completed</c> or <c>cancelled</c>.</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>On a <c>response.failed</c>, why (<c>error</c>).</summary>
	[JsonPropertyName("error")]
	public ResponseFailure? Error { get; init; }
}
