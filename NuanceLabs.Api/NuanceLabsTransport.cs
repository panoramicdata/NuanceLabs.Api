using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace NuanceLabs.Api;

/// <summary>Creates the network handler both clients send through.</summary>
internal static class NuanceLabsTransport
{
	/// <summary>
	/// How long an idle pooled connection is kept. Servers and load balancers close idle keep-alive connections after a few
	/// seconds; reusing one already closed fails with "connection forcibly closed" mid-request, so connections are dropped
	/// first.
	/// </summary>
	internal static readonly TimeSpan PooledConnectionIdleTimeout = TimeSpan.FromSeconds(5);

	/// <summary>How long any pooled connection is kept, so DNS changes (for example a load balancer move) are picked up.</summary>
	internal static readonly TimeSpan PooledConnectionLifetime = TimeSpan.FromMinutes(5);

	/// <summary>
	/// Creates the network handler: the options' <see cref="NuanceLabsClientOptions.ServerCertificateValidationCallback"/>
	/// when set, else trust for the certificate with <see cref="NuanceLabsClientOptions.TrustedServerCertificateThumbprint"/>
	/// (SHA-256) on top of normal validation. Validation is never disabled.
	/// </summary>
	/// <remarks>
	/// Redirects are never followed. The bearer credential would be dropped by <see cref="SocketsHttpHandler"/> when it
	/// follows one (it strips <c>Authorization</c>), but the API documents no redirects, so a 3xx is surfaced as a
	/// <see cref="NuanceLabsApiException"/> as defence in depth.
	/// </remarks>
	internal static SocketsHttpHandler Create(NuanceLabsClientOptions options)
	{
		ArgumentNullException.ThrowIfNull(options);
		var handler = new SocketsHttpHandler
		{
			PooledConnectionIdleTimeout = PooledConnectionIdleTimeout,
			PooledConnectionLifetime = PooledConnectionLifetime,
			AllowAutoRedirect = false
		};
		var callback = options.ServerCertificateValidationCallback
			?? PinnedCallback(NormalizeThumbprint(options.TrustedServerCertificateThumbprint));
		if (callback is not null)
		{
			// The sender is the SslStream, not the request, so the callback is not given one.
			handler.SslOptions.RemoteCertificateValidationCallback = (_, certificate, chain, errors)
				=> callback(AsCertificate2(certificate), chain, errors);
		}

		return handler;
	}

	/// <summary>TLS hands over an <see cref="X509Certificate2"/>; anything else is loaded as one.</summary>
	internal static X509Certificate2? AsCertificate2(X509Certificate? certificate)
		=> certificate switch
		{
			null => null,
			X509Certificate2 certificate2 => certificate2,
			_ => X509CertificateLoader.LoadCertificate(certificate.GetRawCertData())
		};

	private static Func<X509Certificate2?, X509Chain?, SslPolicyErrors, bool>? PinnedCallback(string? pinned)
		=> pinned is null
			? null
			: (certificate, _, errors) => errors == SslPolicyErrors.None
				|| (certificate is not null
					&& string.Equals(certificate.GetCertHashString(HashAlgorithmName.SHA256), pinned, StringComparison.OrdinalIgnoreCase));

	/// <summary>
	/// The hex digits of <paramref name="thumbprint"/> (case and separators ignored), or <see langword="null"/> when it is
	/// empty. Anything other than 64 hex digits (SHA-256) is refused.
	/// </summary>
	internal static string? NormalizeThumbprint(string? thumbprint)
	{
		if (string.IsNullOrWhiteSpace(thumbprint))
		{
			return null;
		}

		var hex = new string([.. thumbprint.Where(Uri.IsHexDigit)]);
		return hex.Length == 64
			? hex
			: throw new ArgumentException("TrustedServerCertificateThumbprint must be a SHA-256 thumbprint (64 hex digits).", nameof(thumbprint));
	}
}
