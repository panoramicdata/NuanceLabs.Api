namespace NuanceLabs.Api.Handlers;

/// <summary>
/// Gives a POST that has no body an explicitly empty one, so it is sent with <c>Content-Length: 0</c>. The API answers 411
/// to a POST without a <c>Content-Length</c> header (for example <c>POST conversation/{id}/end</c> and
/// <c>POST conversation/{id}/abandon</c>), and some HTTP stacks leave it out. The empty content can be sent again, so such a
/// request stays retryable.
/// </summary>
internal sealed class EmptyBodyHandler : DelegatingHandler
{
	/// <inheritdoc />
	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request.Method == HttpMethod.Post && request.Content is null)
		{
			request.Content = new ByteArrayContent([]);
		}

		return base.SendAsync(request, cancellationToken);
	}
}
