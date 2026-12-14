namespace NuanceLabs.Api.Handlers;

/// <summary>
/// Adds the headers the Nuance Labs API needs on every request: the credential as <c>Authorization: Bearer ...</c>,
/// <c>Accept: application/json</c> and a <c>User-Agent</c>. The credential never travels in the URL. The options are copied
/// at construction, and were validated for control characters (which would inject a header line) before the client was built.
/// </summary>
internal sealed class AuthenticationHandler : DelegatingHandler
{
	private readonly string _authorization;
	private readonly string _userAgent;

	public AuthenticationHandler(NuanceLabsClientOptions options)
	{
		_authorization = $"Bearer {options.Credential!.Trim()}";
		_userAgent = string.IsNullOrWhiteSpace(options.UserAgent) ? DefaultUserAgent : options.UserAgent.Trim();
	}

	/// <summary><c>NuanceLabs.Api/&lt;assembly version&gt;</c>.</summary>
	internal static string DefaultUserAgent { get; } = $"NuanceLabs.Api/{typeof(AuthenticationHandler).Assembly.GetName().Version!.ToString(3)}";

	/// <inheritdoc />
	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		request.Headers.Remove("Authorization");
		request.Headers.TryAddWithoutValidation("Authorization", _authorization);
		request.Headers.Accept.Clear();
		request.Headers.Accept.ParseAdd("application/json");
		request.Headers.UserAgent.Clear();
		request.Headers.TryAddWithoutValidation("User-Agent", _userAgent);
		return base.SendAsync(request, cancellationToken);
	}
}
