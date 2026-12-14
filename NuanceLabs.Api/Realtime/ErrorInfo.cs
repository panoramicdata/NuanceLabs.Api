using System.Text.Json.Serialization;
using NuanceLabs.Api.Models;

namespace NuanceLabs.Api.Realtime;

/// <summary>What went wrong, the <c>error</c> field of an <see cref="ErrorEvent"/>.</summary>
public sealed class ErrorInfo : NuanceLabsObject
{
	/// <summary><c>invalid_request_error</c>, or <c>server_error</c> when the problem is on Nuance's side (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The code to tell errors apart in your code, such as <c>command_refused</c> or <c>rate_limit_exceeded</c> (<c>code</c>); the message can change.</summary>
	[JsonPropertyName("code")]
	public string? Code { get; init; }

	/// <summary>A message for the developer (<c>message</c>).</summary>
	[JsonPropertyName("message")]
	public string? Message { get; init; }

	/// <summary>The field at fault (<c>param</c>).</summary>
	[JsonPropertyName("param")]
	public string? Param { get; init; }

	/// <summary>The <see cref="RealtimeCommand.EventId"/> of the command this answers (<c>client_event_id</c>).</summary>
	[JsonPropertyName("client_event_id")]
	public string? ClientEventId { get; init; }
}
