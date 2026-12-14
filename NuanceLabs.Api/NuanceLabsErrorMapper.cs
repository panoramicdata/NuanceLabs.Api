namespace NuanceLabs.Api;

/// <summary>
/// Turns a non-success response into a <see cref="NuanceLabsApiException"/>. Nuance Labs errors are JSON
/// (<c>{"detail":"...","code":"busy","retry_after_seconds":3}</c>), but an empty body, a plain-text body and an HTML page are
/// all tolerated: the message is the body's <c>detail</c>, else its safety <c>error.message</c>, else a plain-text body, else
/// a fallback naming the status. HTML and JSON without a message are never used as messages.
/// </summary>
internal static class NuanceLabsErrorMapper
{
	/// <summary>The longest plain-text body used as a message.</summary>
	internal const int MaxTextLength = NuanceLabsErrorBodyReader.MaxTextLength;

	/// <summary>The most a <c>retry_after_seconds</c> is taken at (a year), so a huge value cannot overflow a <see cref="TimeSpan"/>.</summary>
	internal const long MaxRetryAfterSeconds = NuanceLabsRetryAfterReader.MaxRetryAfterSeconds;

	private const string RequestIdHeader = "request-id";

	public static async Task<Exception?> CreateAsync(HttpResponseMessage response)
	{
		if (response.IsSuccessStatusCode)
		{
			return null;
		}

		var body = await NuanceLabsErrorBodyReader.ReadBodyAsync(response).ConfigureAwait(false);
		var parsed = NuanceLabsErrorBodyReader.ParseBody(body);
		return new NuanceLabsApiException(
			response.StatusCode,
			NuanceLabsErrorBodyReader.MessageOf(parsed, body) ?? FallbackMessage(response),
			NuanceLabsRetryAfterReader.Of(response, parsed),
			parsed?.RequestId ?? HeaderRequestId(response),
			parsed);
	}

	/// <summary>
	/// The wait the response asks for: the <c>Retry-After</c> header (a delta, or the time until its date, never negative),
	/// else the error body's <c>retry_after_seconds</c>. Reading the body buffers it, so the response can still be read by the
	/// caller afterwards.
	/// </summary>
	internal static async Task<TimeSpan?> RetryAfterAsync(HttpResponseMessage response)
		=> NuanceLabsRetryAfterReader.FromHeader(response)
			?? NuanceLabsRetryAfterReader.Of(
				response,
				NuanceLabsErrorBodyReader.ParseBody(await NuanceLabsErrorBodyReader.ReadBodyAsync(response).ConfigureAwait(false)));

	private static string FallbackMessage(HttpResponseMessage response)
		=> $"HTTP {(int)response.StatusCode} ({response.ReasonPhrase ?? response.StatusCode.ToString()})";

	private static string? HeaderRequestId(HttpResponseMessage response)
		=> response.Headers.TryGetValues(RequestIdHeader, out var values) ? values.FirstOrDefault() : null;
}
