using System.Net;
using NuanceLabs.Api.Models.Errors;

namespace NuanceLabs.Api;

/// <summary>Raised when Nuance Labs returns a non-success response (a redirect included).</summary>
/// <remarks>
/// Use <see cref="StatusCode"/> and <see cref="Code"/> to tell errors apart, not the message. An error body that is empty or
/// not JSON leaves every optional property <see langword="null"/>.
/// </remarks>
/// <param name="statusCode">The HTTP status code.</param>
/// <param name="message">
/// The exception message: the <c>detail</c> of the error body (else the <c>message</c> of its safety <c>error</c>, else a
/// plain-text body), or a fallback naming the status.
/// </param>
/// <param name="retryAfter">How long Nuance Labs asked the caller to wait, if it said.</param>
/// <param name="requestId">The request id, from the body's <c>request_id</c> or else the <c>request-id</c> header.</param>
/// <param name="body">The parsed error body, or <see langword="null"/> when there was none.</param>
public sealed class NuanceLabsApiException(HttpStatusCode statusCode, string message, TimeSpan? retryAfter, string? requestId, NuanceLabsErrorBody? body)
	: Exception(message)
{
	/// <summary>The HTTP status code.</summary>
	public HttpStatusCode StatusCode { get; } = statusCode;

	/// <summary>
	/// How long Nuance Labs asked the caller to wait before trying again: the <c>Retry-After</c> header, else the body's
	/// <c>retry_after_seconds</c>; <see langword="null"/> when it did not say.
	/// </summary>
	public TimeSpan? RetryAfter { get; } = retryAfter;

	/// <summary>The request id, to quote to Nuance support: the body's <c>request_id</c>, else the <c>request-id</c> response header.</summary>
	public string? RequestId { get; } = requestId;

	/// <summary>The parsed error body, or <see langword="null"/> when the response had none or it was not a JSON object.</summary>
	public NuanceLabsErrorBody? Body { get; } = body;

	/// <summary>
	/// The error code (see <see cref="NuanceLabsErrorCodes"/>): the body's <c>code</c>, else, for the three 400 safety refusals
	/// that carry none at the top level, the <c>code</c> of <see cref="SafetyError"/>.
	/// </summary>
	public string? Code => Body?.Code ?? Body?.Error?.Code;

	/// <summary>The body's <c>detail</c>: a message for the developer.</summary>
	public string? Detail => Body?.Detail;

	/// <summary>The top-level <c>type</c> of a safety refusal (<c>error</c>).</summary>
	public string? ErrorType => Body?.Type;

	/// <summary>The <c>error</c> object of a safety refusal, with its <c>type</c>, <c>code</c>, <c>message</c> and <c>retry_after_seconds</c>.</summary>
	public NuanceLabsSafetyError? SafetyError => Body?.Error;

	/// <summary>On <c>concurrency_limit</c> (409), how many conversations are running.</summary>
	public int? Active => Body?.Active;

	/// <summary>On <c>concurrency_limit</c> (409), how many conversations may run at once.</summary>
	public int? Limit => Body?.Limit;

	/// <summary>On <c>credits_spent</c> (429), when the credits renew (UTC).</summary>
	public DateTimeOffset? RenewsAt => Body?.RenewsAt;

	/// <summary>On <c>prompt_too_long</c> (400), the longest this personality's prompt may be, in characters.</summary>
	public int? MaxCharacters => Body?.MaxCharacters;
}
