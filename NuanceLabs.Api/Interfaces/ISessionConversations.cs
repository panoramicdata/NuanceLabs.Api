using NuanceLabs.Api.Models.Conversations;
using Refit;

namespace NuanceLabs.Api.Interfaces;

/// <summary>
/// The one conversation a session token was minted for, from your page or app with that token.
/// <see cref="NuanceLabsSessionClient.Conversations"/>.
/// </summary>
public interface ISessionConversations
{
	/// <summary>
	/// Creates a conversation with an unused session token, which spends it (<c>POST conversation</c>). The conversation runs
	/// with what the token was minted with.
	/// </summary>
	/// <remarks>
	/// Handle at least 409 <c>concurrency_limit</c> (see <see cref="NuanceLabsApiException.Active"/> and
	/// <see cref="NuanceLabsApiException.Limit"/>), 429 <c>credits_spent</c>, 429 <c>capacity_unavailable</c> and 503 <c>busy</c>.
	/// Other errors: 400 <c>prompt_too_long</c>, <c>session_too_long</c>, <c>not_served</c>; 401 <c>not_authenticated</c> (the
	/// token is missing, expired or already used); 403 <c>organization_paused</c>, <c>legal_required</c>, <c>legal_blocked</c>,
	/// <c>policy_curfew</c>; 429 <c>start_limit</c>; 503 <c>unavailable</c> and <c>maintenance</c>.
	/// </remarks>
	/// <param name="request">The conversation to create; <c>new()</c> for the defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The conversation.</returns>
	[Post("conversation")]
	Task<Conversation> CreateAsync([Body] CreateConversationRequest request, CancellationToken cancellationToken);

	/// <summary>Reads a conversation's current state (<c>GET conversation/{id}</c>).</summary>
	/// <param name="conversationId">The conversation's id.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The conversation.</returns>
	[Get("conversation/{conversationId}")]
	Task<Conversation> GetAsync(Guid conversationId, CancellationToken cancellationToken);

	/// <summary>
	/// Gets the conversation's events after the id <paramref name="after"/>, oldest first (<c>GET conversation/{id}/events?after=</c>):
	/// that its AI persona is getting ready, the room to join, its time limit once the persona starts, and its end. The
	/// server holds the request open for up to 20 seconds while nothing happens, and an empty list means ask again with the
	/// same <paramref name="after"/>.
	/// </summary>
	/// <remarks>
	/// An open request keeps the conversation alive, so keep one open from creation to the end; the conversation ends if no
	/// request arrives for 90 seconds. The per-attempt <see cref="NuanceLabsClientOptions.Timeout"/> must comfortably exceed
	/// 20 seconds (the default is 100). On a failure or timeout, ask again with the same <paramref name="after"/>: no events
	/// are lost.
	/// </remarks>
	/// <param name="conversationId">The conversation's id.</param>
	/// <param name="after">The largest event id you have seen, or 0 (or <see langword="null"/>, which sends no <c>after</c>) for the beginning.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The events after <paramref name="after"/>, empty when nothing happened.</returns>
	[Get("conversation/{conversationId}/events")]
	Task<SessionEvents> GetEventsAsync(Guid conversationId, long? after, CancellationToken cancellationToken);

	/// <summary>
	/// Gives up on a conversation that has not started, freeing its place under your limit on conversations at once
	/// (<c>POST conversation/{id}/abandon</c>). A conversation that started or ended is left as it is.
	/// </summary>
	/// <remarks>Sends <c>Content-Length: 0</c>, which the API requires.</remarks>
	/// <param name="conversationId">The conversation's id.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>Where the conversation stands.</returns>
	[Post("conversation/{conversationId}/abandon")]
	Task<QueueState> AbandonAsync(Guid conversationId, CancellationToken cancellationToken);
}
