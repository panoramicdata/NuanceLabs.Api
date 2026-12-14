using NuanceLabs.Api.Models;
using Refit;

namespace NuanceLabs.Api.Test.Support;

/// <summary>Sends any verb to any path through a client's full pipeline (via <c>NuanceLabsClientBase.For&lt;IProbe&gt;()</c>).</summary>
public interface IProbe
{
	[Get("{**path}")]
	Task<ProbeObject> GetAsync(string path, CancellationToken cancellationToken);

	[Head("{**path}")]
	Task HeadAsync(string path, CancellationToken cancellationToken);

	[Post("{**path}")]
	Task PostAsync(string path, [Body] IDictionary<string, string?> body, CancellationToken cancellationToken);

	[Post("{**path}")]
	Task PostEmptyAsync(string path, CancellationToken cancellationToken);

	[Put("{**path}")]
	Task PutAsync(string path, [Body] IDictionary<string, string?> body, CancellationToken cancellationToken);

	[Delete("{**path}")]
	Task DeleteAsync(string path, CancellationToken cancellationToken);
}

/// <summary>Any Nuance Labs object, for probes.</summary>
public sealed class ProbeObject : NuanceLabsObject
{
	/// <summary>The object's ID.</summary>
	public long Id { get; init; }

	/// <summary>The object's name.</summary>
	public string? Name { get; init; }
}
