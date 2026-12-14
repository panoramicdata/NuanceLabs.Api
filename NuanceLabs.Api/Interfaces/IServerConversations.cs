using NuanceLabs.Api.Models.Conversations;
using Refit;

namespace NuanceLabs.Api.Interfaces;

/// <summary>
/// Your organization's conversations, from your server with an API key. They reach only your own organization's
/// conversations. <see cref="NuanceLabsClient.Conversations"/>.
/// </summary>
public interface IServerConversations
{
	/// <summary>
	/// Lists your organization's active conversations, ones still starting included, oldest first (<c>GET conversations/active</c>):
	/// the ones its limit on conversations at once counts. The list is not paged.
	/// </summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The active conversations.</returns>
	[Get("conversations/active")]
	Task<ActiveConversations> ListActiveAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Gets what the person and the AI persona said in a conversation, turn by turn, with each word's time
	/// (<c>GET conversation/{id}/transcript</c>). It is ready shortly after the conversation ends.
	/// </summary>
	/// <remarks>Another organization's conversation answers 404.</remarks>
	/// <param name="conversationId">The conversation's id.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The transcript, or <see langword="null"/> until it is ready.</returns>
	[Get("conversation/{conversationId}/transcript")]
	Task<Transcript?> GetTranscriptAsync(Guid conversationId, CancellationToken cancellationToken);

	/// <summary>
	/// Ends one of your organization's conversations the way it ends when the person hangs up (<c>POST conversation/{id}/end</c>).
	/// One that has not started ends at once; a running one ends within a few seconds, once the persona leaves, and its place
	/// counts until then. One already over is left as it is. Ending twice is safe.
	/// </summary>
	/// <remarks>
	/// Sends <c>Content-Length: 0</c>, which the API requires. The answer is the conversation as it stands, so a running one
	/// can still say <c>connected</c>. For now the page's <c>session.closed</c> may name the reason <c>error</c> rather than
	/// <c>close_requested</c>. Errors: 404 for an unknown or another organization's conversation; 503 <c>unavailable</c>.
	/// </remarks>
	/// <param name="conversationId">The conversation's id.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The conversation as it stands.</returns>
	[Post("conversation/{conversationId}/end")]
	Task<ConversationState> EndAsync(Guid conversationId, CancellationToken cancellationToken);
}
