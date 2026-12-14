using System.Text.Json;
using NuanceLabs.Api.Models.Errors;

namespace NuanceLabs.Api;

/// <summary>Reads an error response's body and picks the message out of it.</summary>
internal static class NuanceLabsErrorBodyReader
{
	/// <summary>The longest plain-text body used as a message.</summary>
	internal const int MaxTextLength = 500;

	/// <summary>The message of the response: the body's <c>detail</c>, else its <c>error.message</c>, else plain text, else <see langword="null"/>.</summary>
	internal static string? MessageOf(NuanceLabsErrorBody? parsed, string body)
		=> NonBlank(parsed?.Detail) ?? NonBlank(parsed?.Error?.Message) ?? PlainText(body);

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

	internal static async Task<string> ReadBodyAsync(HttpResponseMessage response)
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
}
