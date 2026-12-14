using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Errors;

/// <summary>
/// The <c>error</c> object of a safety refusal (<c>policy_error</c> or <c>invalid_request_error</c>). Tell refusals apart by
/// <see cref="Type"/>, then by <see cref="Code"/>.
/// </summary>
public sealed class NuanceLabsSafetyError : NuanceLabsObject
{
	/// <summary>
	/// <c>policy_error</c> when Nuance's Acceptable Use Policy review or its enforcement stopped the request, or
	/// <c>invalid_request_error</c> when the request ran into a fixed limit of the product.
	/// </summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The refusal code, such as <c>app_review_refused</c> (see <see cref="NuanceLabsErrorCodes"/>).</summary>
	[JsonPropertyName("code")]
	public string? Code { get; init; }

	/// <summary>A message for the developer.</summary>
	[JsonPropertyName("message")]
	public string? Message { get; init; }

	/// <summary>How long to wait before trying again, in seconds, when the refusal is a pause.</summary>
	[JsonPropertyName("retry_after_seconds")]
	public long? RetryAfterSeconds { get; init; }
}
