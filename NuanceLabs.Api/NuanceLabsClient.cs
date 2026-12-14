namespace NuanceLabs.Api;

/// <summary>
/// Client for the server side of the Nuance Labs API (an AI avatar conversation service), authenticated with a server API
/// key (<see cref="NuanceLabsServerClientOptions"/>). Each group of endpoints is a property (for example
/// <see cref="Usage"/>); the groups are created on first use.
/// </summary>
/// <remarks>
/// <para>
/// Use it from your server to mint session tokens (<see cref="SessionTokens"/>), list and end conversations and read
/// transcripts (<see cref="Conversations"/>), and read your limits and credits (<see cref="Usage"/>). The token it mints is
/// what a browser or app hands to <see cref="NuanceLabsSessionClient"/>.
/// </para>
/// <para>
/// Retries, read-only mode, errors and disposal are described on <see cref="NuanceLabsClientBase"/>.
/// </para>
/// </remarks>
public sealed partial class NuanceLabsClient : NuanceLabsClientBase
{
	/// <summary>Creates a client.</summary>
	/// <param name="options">Connection options.</param>
	public NuanceLabsClient(NuanceLabsServerClientOptions options)
		: base(options, NuanceLabsTransport.Create(Validated(options)))
	{
	}

	/// <summary>
	/// Creates a client that sends requests through <paramref name="innerHandler"/> (for example a proxy-aware or
	/// instrumented handler). The client takes ownership of the handler and disposes it. Certificate options are ignored:
	/// configure certificate validation on the handler instead.
	/// </summary>
	/// <param name="options">Connection options.</param>
	/// <param name="innerHandler">The handler that sends requests to the network.</param>
	public NuanceLabsClient(NuanceLabsServerClientOptions options, HttpMessageHandler innerHandler)
		: base(options, innerHandler)
	{
	}
}
