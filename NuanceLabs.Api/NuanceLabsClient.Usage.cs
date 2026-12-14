using NuanceLabs.Api.Interfaces;

namespace NuanceLabs.Api;

public sealed partial class NuanceLabsClient
{
	/// <summary>Limits and credits (<c>usage</c>).</summary>
	public IUsage Usage => field ??= For<IUsage>();
}
