using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.SessionTokens;

/// <summary>A session token to hand to your page or app (<c>POST session-tokens</c>, status 201).</summary>
public sealed class SessionTokenResponse : NuanceLabsObject
{
	/// <summary>The session token, <c>st_...</c>, for your page or app to create the conversation with (<c>token</c>). Treat it as a secret.</summary>
	[JsonPropertyName("token")]
	public string? Token { get; init; }

	/// <summary>
	/// When the token stops being able to start a conversation, UTC (<c>expires_at</c>). Once it has started one, it lasts as
	/// long as that conversation.
	/// </summary>
	[JsonPropertyName("expires_at")]
	public DateTimeOffset? ExpiresAt { get; init; }

	/// <summary>
	/// What to change in how you mint tokens (<c>warnings</c>); empty when nothing. Check it while you build: it names each
	/// tool the conversation will run without, and says when <c>end_user_id</c> was missing.
	/// </summary>
	[JsonPropertyName("warnings")]
	public IReadOnlyList<string> Warnings { get; init; } = [];
}
