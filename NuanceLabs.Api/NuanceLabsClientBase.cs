using Refit;
using NuanceLabs.Api.Handlers;
using NuanceLabs.Api.Serialization;

namespace NuanceLabs.Api;

/// <summary>
/// The shared base of both Nuance Labs clients: one HTTP pipeline (authentication, retries, optional read-only guard) and
/// the Refit settings every endpoint group is created with.
/// </summary>
/// <remarks>
/// <para>
/// Every request sends the credential as <c>Authorization: Bearer ...</c> and retries transient failures, including 429 and
/// 503 (honouring <c>Retry-After</c> and the error body's <c>retry_after_seconds</c>). Non-success responses, redirects
/// included, raise <see cref="NuanceLabsApiException"/>; a failure to send raises the transport's own exception (such as
/// <see cref="HttpRequestException"/>, or <see cref="TimeoutException"/> when an attempt exceeds
/// <see cref="NuanceLabsClientOptions.Timeout"/>).
/// </para>
/// <para>
/// A client is thread-safe and intended to be long-lived for a server (<see cref="NuanceLabsClient"/>) or to live as long as
/// one conversation for a session (<see cref="NuanceLabsSessionClient"/>); dispose it when done.
/// </para>
/// </remarks>
public abstract class NuanceLabsClientBase : IDisposable
{
	private readonly HttpMessageHandler _pipeline;
	private readonly HttpClient _httpClient;

	private protected NuanceLabsClientBase(NuanceLabsClientOptions options, HttpMessageHandler innerHandler)
	{
		ArgumentNullException.ThrowIfNull(innerHandler);
		Validated(options);
		BaseAddress = CreateBaseAddress(options.BaseUrl);
		_pipeline = CreatePipeline(options, innerHandler);
		_httpClient = new HttpClient(_pipeline, disposeHandler: false)
		{
			BaseAddress = BaseAddress,
			// The per-attempt timeout is applied inside RetryHandler so retries and Retry-After waits are not cut short.
			Timeout = System.Threading.Timeout.InfiniteTimeSpan
		};
	}

	/// <summary>The base address every endpoint path is appended to, always ending in <c>/</c>.</summary>
	public Uri BaseAddress { get; }

	/// <summary>The Refit settings shared by every endpoint group.</summary>
	internal static RefitSettings Settings { get; } = new()
	{
		ContentSerializer = new NuanceLabsContentSerializer(),
		// Interface paths are relative (no leading slash) so they append to a path-prefixed BaseUrl.
		UrlResolution = UrlResolutionMode.Rfc3986,
		UrlParameterFormatter = new NuanceLabsUrlParameterFormatter(),
		// Unbuffered, Refit sends a serialized body as a read-once push stream, which cannot be retried.
		Buffered = true,
		ExceptionFactory = response => new ValueTask<Exception?>(NuanceLabsErrorMapper.CreateAsync(response)),
		// Refit would wrap every exception thrown while sending in its ApiRequestException; surface them as themselves
		// (TimeoutException, HttpRequestException, ObjectDisposedException...), as documented.
		TransportExceptionFactory = static (_, exception, _) => exception
	};

	internal T For<T>() => RestService.For<T>(_httpClient, Settings);

	/// <inheritdoc />
	public void Dispose()
	{
		_httpClient.Dispose();
		_pipeline.Dispose();
		GC.SuppressFinalize(this);
	}

	// Validation comes before the transport is created, so invalid options do not leave an undisposed network handler.
	private protected static TOptions Validated<TOptions>(TOptions options)
		where TOptions : NuanceLabsClientOptions
	{
		ArgumentNullException.ThrowIfNull(options);
		options.Validate();
		return options;
	}

	private static Uri CreateBaseAddress(string baseUrl)
		=> new(baseUrl.EndsWith('/') ? baseUrl : baseUrl + "/");

	private static HttpMessageHandler CreatePipeline(NuanceLabsClientOptions options, HttpMessageHandler innerHandler)
	{
		HttpMessageHandler handler = new RetryHandler(options) { InnerHandler = innerHandler };
		handler = new EmptyBodyHandler { InnerHandler = handler };
		handler = new AuthenticationHandler(options) { InnerHandler = handler };
		if (options.IsReadOnly)
		{
			handler = new ReadOnlyHandler { InnerHandler = handler };
		}

		return handler;
	}
}
