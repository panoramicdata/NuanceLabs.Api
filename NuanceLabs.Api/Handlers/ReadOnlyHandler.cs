namespace NuanceLabs.Api.Handlers;

/// <summary>
/// Refuses, before anything is sent, every request other than GET or HEAD. The Nuance Labs API has no read-only POSTs: every
/// POST either spends credits (minting a session token, creating a conversation) or changes a conversation (ending or
/// abandoning it). See <see cref="NuanceLabsClientOptions.IsReadOnly"/>.
/// </summary>
internal sealed class ReadOnlyHandler : DelegatingHandler
{
	/// <inheritdoc />
	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request.Method != HttpMethod.Get && request.Method != HttpMethod.Head)
		{
			throw new NuanceLabsReadOnlyException(request.Method.Method, request.RequestUri!.GetLeftPart(UriPartial.Path));
		}

		return base.SendAsync(request, cancellationToken);
	}
}
