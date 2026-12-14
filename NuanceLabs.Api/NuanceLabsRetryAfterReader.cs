using NuanceLabs.Api.Models.Errors;

namespace NuanceLabs.Api;

/// <summary>Reads the wait an error response asks for, from its <c>Retry-After</c> header or its error body.</summary>
internal static class NuanceLabsRetryAfterReader
{
	/// <summary>The most a <c>retry_after_seconds</c> is taken at (a year), so a huge value cannot overflow a <see cref="TimeSpan"/>.</summary>
	internal const long MaxRetryAfterSeconds = 31_536_000;

	/// <summary>The header's wait, else the body's <c>retry_after_seconds</c>, else <see langword="null"/>.</summary>
	internal static TimeSpan? Of(HttpResponseMessage response, NuanceLabsErrorBody? body)
		=> FromHeader(response) ?? FromBody(body);

	private static TimeSpan? FromBody(NuanceLabsErrorBody? body)
		=> (body?.RetryAfterSeconds ?? body?.Error?.RetryAfterSeconds) is { } seconds
			? TimeSpan.FromSeconds(Math.Clamp(seconds, 0, MaxRetryAfterSeconds))
			: null;

	internal static TimeSpan? FromHeader(HttpResponseMessage response)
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
}
