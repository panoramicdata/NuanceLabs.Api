using Microsoft.Extensions.Configuration;

namespace NuanceLabs.Api.IntegrationTest;

/// <summary>
/// Builds clients for the live Nuance Labs API, configured from user secrets or environment variables.
/// </summary>
/// <remarks>
/// Requires <c>NuanceLabs:ApiKey</c> (a server API key, <c>nk_...</c>); <c>NuanceLabs:BaseUrl</c> is optional and defaults to
/// <see cref="NuanceLabsClientOptions.DefaultBaseUrl"/>. Set the key with
/// <c>dotnet user-secrets set NuanceLabs:ApiKey &lt;key&gt; --project NuanceLabs.Api.IntegrationTest</c>, or as
/// <c>NuanceLabs__ApiKey</c> in the environment. A missing key fails the tests with a message naming it; nothing is skipped.
/// </remarks>
public sealed class NuanceLabsFixture : IDisposable
{
	private readonly Lazy<NuanceLabsClient> _client;

	public NuanceLabsFixture()
	{
		Configuration = new ConfigurationBuilder()
			.AddUserSecrets<NuanceLabsFixture>()
			.AddEnvironmentVariables()
			.Build();
		_client = new Lazy<NuanceLabsClient>(() => new NuanceLabsClient(CreateServerOptions()));
	}

	public IConfiguration Configuration { get; }

	/// <summary>A server client authenticated as configured, with <see cref="NuanceLabsClientOptions.IsReadOnly"/> on.</summary>
	public NuanceLabsClient Client => _client.Value;

	/// <summary>Builds read-only server options from configuration, failing loudly when the key is missing.</summary>
	public NuanceLabsServerClientOptions CreateServerOptions() => CreateServerOptions(static _ => { });

	/// <summary>
	/// Builds read-only server options from configuration, then lets <paramref name="tweak"/> change them. Turning
	/// <see cref="NuanceLabsClientOptions.IsReadOnly"/> off is reserved for the write cycle, which ends what it starts.
	/// </summary>
	public NuanceLabsServerClientOptions CreateServerOptions(Action<NuanceLabsServerClientOptions> tweak)
	{
		var options = new NuanceLabsServerClientOptions
		{
			ApiKey = Required("NuanceLabs:ApiKey"),
			IsReadOnly = true,
			MaxRetries = 2
		};
		ApplyBaseUrl(options);
		tweak(options);
		return options;
	}

	/// <summary>Builds read-only session options carrying <paramref name="sessionToken"/>, then lets <paramref name="tweak"/> change them.</summary>
	public NuanceLabsSessionClientOptions CreateSessionOptions(string sessionToken, Action<NuanceLabsSessionClientOptions> tweak)
	{
		var options = new NuanceLabsSessionClientOptions
		{
			SessionToken = sessionToken,
			IsReadOnly = true,
			MaxRetries = 2
		};
		ApplyBaseUrl(options);
		tweak(options);
		return options;
	}

	/// <summary>The configured server API key, for the one test that tries it on a session route.</summary>
	public string ApiKey => Required("NuanceLabs:ApiKey");

	private void ApplyBaseUrl(NuanceLabsClientOptions options)
	{
		if (Configuration["NuanceLabs:BaseUrl"] is { Length: > 0 } baseUrl)
		{
			options.BaseUrl = baseUrl;
		}
	}

	private string Required(string key)
		=> Configuration[key] is { Length: > 0 } value
			? value
			: throw new InvalidOperationException(
				$"Integration tests need '{key}'. Set it with 'dotnet user-secrets set {key} <value> --project NuanceLabs.Api.IntegrationTest', "
				+ $"or as the environment variable {key.Replace(":", "__", StringComparison.Ordinal)}. See docs/TESTING.md.");

	public void Dispose()
	{
		if (_client.IsValueCreated)
		{
			_client.Value.Dispose();
		}
	}
}
