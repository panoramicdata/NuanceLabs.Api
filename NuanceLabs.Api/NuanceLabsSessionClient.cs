namespace NuanceLabs.Api;

/// <summary>
/// Client for the session side of the Nuance Labs API, authenticated with a session token
/// (<see cref="NuanceLabsSessionClientOptions"/>). Each group of endpoints is a property (for example
/// <see cref="Conversations"/>); the groups are created on first use.
/// </summary>
/// <remarks>
/// <para>
/// Use it from a page or app to create the one conversation the token was minted for, read its state, follow its events and
/// abandon it before it starts. This library does not join the LiveKit room the conversation runs in; see the
/// <c>NuanceLabs.Api.Realtime</c> namespace for models of the room's data channel.
/// </para>
/// <para>
/// Retries, read-only mode, errors and disposal are described on <see cref="NuanceLabsClientBase"/>.
/// </para>
/// </remarks>
public sealed partial class NuanceLabsSessionClient : NuanceLabsClientBase
{
	/// <summary>Creates a client.</summary>
	/// <param name="options">Connection options.</param>
	public NuanceLabsSessionClient(NuanceLabsSessionClientOptions options)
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
	public NuanceLabsSessionClient(NuanceLabsSessionClientOptions options, HttpMessageHandler innerHandler)
		: base(options, innerHandler)
	{
	}
}
