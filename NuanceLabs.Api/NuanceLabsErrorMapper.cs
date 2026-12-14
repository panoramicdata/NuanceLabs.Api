using System.Text.Json;
using NuanceLabs.Api.Models.Errors;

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
	internal const int MaxTextLength = 500;

	/// <summary>The most a <c>retry_after_seconds</c> is taken at (a year), so a huge value cannot overflow a <see cref="TimeSpan"/>.</summary>
	internal const long MaxRetryAfterSeconds = 31_536_000;

	private const string RequestIdHeader = "request-id";

	public static async Task<Exception?> CreateAsync(HttpResponseMessage response)
	{
		if (response.IsSuccessStatusCode)
		{
			return null;
		}

		var body = await ReadBodyAsync(response).ConfigureAwait(false);
		var parsed = ParseBody(body);
		var text = MessageOf(parsed)
			?? PlainText(body)
			?? $"HTTP {(int)response.StatusCode} ({response.ReasonPhrase ?? response.StatusCode.ToString()})";
		return new NuanceLabsApiException(
			response.StatusCode,
			text,
			RetryAfterOf(response, parsed),
			parsed?.RequestId ?? HeaderRequestId(response),
			parsed);
	}

	/// <summary>
	/// The wait the response asks for: the <c>Retry-After</c> header (a delta, or the time until its date, never negative),
	/// else the error body's <c>retry_after_seconds</c>. Reading the body buffers it, so the response can still be read by the
	/// caller afterwards.
	/// </summary>
	internal static async Task<TimeSpan?> RetryAfterAsync(HttpResponseMessage response)
		=> HeaderRetryAfter(response)
			?? RetryAfterOf(response, ParseBody(await ReadBodyAsync(response).ConfigureAwait(false)));

	private static TimeSpan? RetryAfterOf(HttpResponseMessage response, NuanceLabsErrorBody? body)
		=> HeaderRetryAfter(response)
			?? (body?.RetryAfterSeconds ?? body?.Error?.RetryAfterSeconds) switch
			{
				{ } seconds => TimeSpan.FromSeconds(Math.Clamp(seconds, 0, MaxRetryAfterSeconds)),
				_ => null
			};

	private static TimeSpan? HeaderRetryAfter(HttpResponseMessage response)
	{
		var header = response.Headers.RetryAfter;
		if (header?.Delta is { } delta)
		{
			return delta;
		}

		if (header?.Date is { } date)
		{
			var wait = date - DateTimeOffset.UtcNow;
			return wait > TimeSpan.Zero ? wait : TimeSpan.Zero;
		}

		return null;
	}

	private static string? HeaderRequestId(HttpResponseMessage response)
		=> response.Headers.TryGetValues(RequestIdHeader, out var values) ? values.FirstOrDefault() : null;

	/// <summary>The error body, or <see langword="null"/> when <paramref name="body"/> is not a JSON object.</summary>
	internal static NuanceLabsErrorBody? ParseBody(string body)
	{
		try
		{
			return JsonSerializer.Deserialize<NuanceLabsErrorBody>(body, NuanceLabsJson.Options);
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private static string? MessageOf(NuanceLabsErrorBody? body)
		=> NonBlank(body?.Detail) ?? NonBlank(body?.Error?.Message);

	private static string? NonBlank(string? text)
		=> text?.Trim() is { Length: > 0 } trimmed ? trimmed : null;

	/// <summary>The body as a message when it is plain text: not empty, not HTML and not JSON (including a bare JSON null).</summary>
	private static string? PlainText(string body)
	{
		var trimmed = body.Trim();
		if (trimmed.Length == 0 || trimmed == "null" || trimmed[0] is '<' or '{' or '[')
		{
			return null;
		}

		return trimmed.Length > MaxTextLength ? trimmed[..MaxTextLength] + "..." : trimmed;
	}

	private static async Task<string> ReadBodyAsync(HttpResponseMessage response)
	{
		try
		{
			return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
		}
		catch (Exception exception) when (exception is InvalidOperationException or HttpRequestException or IOException)
		{
			// An unsupported charset in Content-Type, or a connection lost while reading: report the status, not the read.
			return string.Empty;
		}
	}
}
