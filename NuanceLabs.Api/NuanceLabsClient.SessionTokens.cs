using NuanceLabs.Api.Interfaces;

namespace NuanceLabs.Api;

public sealed partial class NuanceLabsClient
{
	/// <summary>Session tokens (<c>session-tokens</c>).</summary>
	public ISessionTokens SessionTokens => field ??= For<ISessionTokens>();
}
