using NuanceLabs.Api.Models.SessionTokens;
using Refit;

namespace NuanceLabs.Api.Interfaces;

/// <summary>Session tokens, minted from your server with an API key. <see cref="NuanceLabsClient.SessionTokens"/>.</summary>
public interface ISessionTokens
{
	/// <summary>
	/// Mints a session token that your page or app can start one Nuance Live conversation with (<c>POST session-tokens</c>).
	/// Call it from your server, never from a browser. What you send here (the interface and its setup, the personality and
	/// your id for the person) is fixed for the conversation the token creates. A token must start its conversation within 60
	/// seconds.
	/// </summary>
	/// <remarks>
	/// Minting a token counts toward <c>limits.hourly_conversations</c> and can be refused for the first use of a new prompt
	/// while Nuance reviews it. Errors: 400 <c>unknown_persona</c>, <c>reserved_persona</c>, <c>prompt_too_long</c>,
	/// <c>unknown_interface</c> and the safety refusals <c>app_review_refused</c>, <c>app_review_held</c> and
	/// <c>instructions_refused</c>; 403 <c>organization_paused</c>; 422 <c>interface_setup</c>; 429 <c>start_limit</c> and
	/// <c>credits_spent</c>.
	/// </remarks>
	/// <param name="request">The conversation the token will create and who it is for.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The token, when it expires, and any warnings.</returns>
	[Post("session-tokens")]
	Task<SessionTokenResponse> CreateAsync([Body] CreateSessionTokenRequest request, CancellationToken cancellationToken);
}
