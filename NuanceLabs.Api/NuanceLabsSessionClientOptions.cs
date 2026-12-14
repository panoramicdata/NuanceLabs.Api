namespace NuanceLabs.Api;

/// <summary>
/// Configuration for <see cref="NuanceLabsSessionClient"/>, the browser and app side of the Nuance Labs API: creating,
/// reading, following and abandoning the one conversation a session token was minted for.
/// </summary>
/// <remarks>
/// Your server mints the <see cref="SessionToken"/> (<c>st_...</c>) with <see cref="NuanceLabsClient"/>. It must start its
/// conversation within 60 seconds, starts exactly one, and then works only for that conversation, until 300 seconds after it
/// ends.
/// </remarks>
public sealed class NuanceLabsSessionClientOptions : NuanceLabsClientOptions
{
	/// <summary>
	/// The session token, sent as <c>Authorization: Bearer &lt;token&gt;</c>. Required; the library checks only that it is not
	/// empty and holds no control characters.
	/// </summary>
	public string? SessionToken { get; set; }

	/// <inheritdoc />
	internal override string? Credential => SessionToken;

	/// <inheritdoc />
	private protected override string CredentialName => nameof(SessionToken);
}
