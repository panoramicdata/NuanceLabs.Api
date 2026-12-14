using NuanceLabs.Api.Models.Usage;
using Refit;

namespace NuanceLabs.Api.Interfaces;

/// <summary>Your organization's limits and credits, from your server with an API key. <see cref="NuanceLabsClient.Usage"/>.</summary>
public interface IUsage
{
	/// <summary>
	/// Gets your organization's limits, today's credits, your credit balance and what is available in all, and how many
	/// conversations its API keys hold active now (<c>GET usage</c>). Check it before starting a conversation to avoid a 409 or
	/// 429.
	/// </summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The usage report.</returns>
	[Get("usage")]
	Task<UsageReport> GetAsync(CancellationToken cancellationToken);
}
