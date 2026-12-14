namespace NuanceLabs.Api;

/// <summary>
/// Configuration for <see cref="NuanceLabsClient"/>, the server side of the Nuance Labs API: minting session tokens, listing
/// and ending conversations, reading transcripts and reading usage.
/// </summary>
/// <remarks>
/// The <see cref="ApiKey"/> (<c>nk_...</c>) belongs on your server only. Never put it in a web page or an app; the API
/// refuses it from a browser on another site (<c>api_key_in_browser</c>). Create one on your organization's API keys page on
/// the Nuance platform.
/// </remarks>
public sealed class NuanceLabsServerClientOptions : NuanceLabsClientOptions
{
	/// <summary>
	/// The server API key, sent as <c>Authorization: Bearer &lt;key&gt;</c>. Required; the library checks only that it is not
	/// empty and holds no control characters, not its prefix.
	/// </summary>
	public string? ApiKey { get; set; }

	/// <inheritdoc />
	internal override string? Credential => ApiKey;

	/// <inheritdoc />
	private protected override string CredentialName => nameof(ApiKey);
}
