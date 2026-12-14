using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Errors;

/// <summary>
/// The JSON body of an error response: <c>{"detail":"...","code":"busy","retry_after_seconds":3}</c>, with a few extra fields
/// on some errors. Every field is optional, and an unrecognised one is kept in
/// <see cref="NuanceLabsObject.AdditionalProperties"/>.
/// </summary>
/// <remarks>
/// The documentation names the extra fields (<c>active</c>, <c>limit</c>, <c>renews_at</c>, <c>max_characters</c>,
/// <c>reason</c>) beside the error codes they belong to without saying where they sit; this model reads them at the top
/// level, next to <c>code</c>.
/// </remarks>
public sealed class NuanceLabsErrorBody : NuanceLabsObject
{
	/// <summary>
	/// A message for you, the developer. On a <c>422</c> it says what is wrong and where. Not meant for matching: use
	/// <see cref="Code"/>.
	/// </summary>
	[JsonPropertyName("detail")]
	public string? Detail { get; init; }

	/// <summary>The error code, such as <c>busy</c> or <c>concurrency_limit</c> (see <see cref="NuanceLabsErrorCodes"/>).</summary>
	[JsonPropertyName("code")]
	public string? Code { get; init; }

	/// <summary>How long to wait before trying again, in seconds, on <c>start_limit</c>, <c>busy</c> and similar errors.</summary>
	[JsonPropertyName("retry_after_seconds")]
	public long? RetryAfterSeconds { get; init; }

	/// <summary>The top-level <c>type</c> of a safety refusal, <c>error</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The safety refusal's <c>error</c> object, when this is a safety refusal.</summary>
	[JsonPropertyName("error")]
	public NuanceLabsSafetyError? Error { get; init; }

	/// <summary>The request id of a safety refusal, to quote to Nuance support.</summary>
	[JsonPropertyName("request_id")]
	public string? RequestId { get; init; }

	/// <summary>On <c>concurrency_limit</c>, how many conversations are running.</summary>
	[JsonPropertyName("active")]
	public int? Active { get; init; }

	/// <summary>On <c>concurrency_limit</c>, how many conversations may run at once.</summary>
	[JsonPropertyName("limit")]
	public int? Limit { get; init; }

	/// <summary>On <c>credits_spent</c>, when the credits renew (UTC).</summary>
	[JsonPropertyName("renews_at")]
	public DateTimeOffset? RenewsAt { get; init; }

	/// <summary>On <c>prompt_too_long</c>, the longest this personality's prompt may be, in characters.</summary>
	[JsonPropertyName("max_characters")]
	public int? MaxCharacters { get; init; }

	/// <summary>On <c>legal_blocked</c>, why: <c>region</c>.</summary>
	[JsonPropertyName("reason")]
	public string? Reason { get; init; }
}
