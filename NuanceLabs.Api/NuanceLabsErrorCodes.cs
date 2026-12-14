namespace NuanceLabs.Api;

/// <summary>
/// The documented <c>code</c> values of Nuance Labs error responses, with the HTTP status each comes with. Match on the
/// status and the code, not on <see cref="NuanceLabsApiException.Detail"/>, which can change.
/// </summary>
public static class NuanceLabsErrorCodes
{
	/// <summary>400: <c>personality.persona_id</c> names no character you can use.</summary>
	public static string UnknownPersona { get; } = "unknown_persona";

	/// <summary>400: <c>personality.persona_id</c> names a character kept for the Nuance app.</summary>
	public static string ReservedPersona { get; } = "reserved_persona";

	/// <summary>400: the prompt is too long; <see cref="NuanceLabsApiException.MaxCharacters"/> says how long it may be.</summary>
	public static string PromptTooLong { get; } = "prompt_too_long";

	/// <summary>400: the body's <c>interface</c> names something Nuance does not offer.</summary>
	public static string UnknownInterface { get; } = "unknown_interface";

	/// <summary>400: <c>max_session_seconds</c> is longer than a conversation may run.</summary>
	public static string SessionTooLong { get; } = "session_too_long";

	/// <summary>400: the conversation cannot be served as it is set up right now; none was created.</summary>
	public static string NotServed { get; } = "not_served";

	/// <summary>400: Nuance's review refused the prompt or tools (a safety refusal).</summary>
	public static string AppReviewRefused { get; } = "app_review_refused";

	/// <summary>400: the organization has used today's reviews (a safety refusal).</summary>
	public static string AppReviewHeld { get; } = "app_review_held";

	/// <summary>400: the prompt or tools ask for something the persona never does (a safety refusal).</summary>
	public static string InstructionsRefused { get; } = "instructions_refused";

	/// <summary>401: the credential is missing or wrong, or a session token expired or was already used.</summary>
	public static string NotAuthenticated { get; } = "not_authenticated";

	/// <summary>401: the API key was revoked, or the key that created the session token was.</summary>
	public static string ApiKeyRevoked { get; } = "api_key_revoked";

	/// <summary>403: an API key was sent from a web page on another site.</summary>
	public static string ApiKeyInBrowser { get; } = "api_key_in_browser";

	/// <summary>403: the route takes an API key and the credential is another kind.</summary>
	public static string ApiKeyRequired { get; } = "api_key_required";

	/// <summary>403: the credential cannot call this route.</summary>
	public static string CredentialNotAllowed { get; } = "credential_not_allowed";

	/// <summary>403: the organization is paused for review.</summary>
	public static string OrganizationPaused { get; } = "organization_paused";

	/// <summary>403: the organization is suspended for breaking the Acceptable Use Policy.</summary>
	public static string OrganizationSuspended { get; } = "organization_suspended";

	/// <summary>403: new conversations are paused after repeated violations.</summary>
	public static string PolicyCurfew { get; } = "policy_curfew";

	/// <summary>403: the account has not accepted the developer agreement and acceptable use policy, or failed the age check.</summary>
	public static string LegalRequired { get; } = "legal_required";

	/// <summary>403: the browser is in a region Nuance is not offered in.</summary>
	public static string LegalBlocked { get; } = "legal_blocked";

	/// <summary>409: the organization already runs as many conversations at once as its plan allows.</summary>
	public static string ConcurrencyLimit { get; } = "concurrency_limit";

	/// <summary>429: as many conversations or tokens were started in the last hour as the plan allows.</summary>
	public static string StartLimit { get; } = "start_limit";

	/// <summary>429: the credits are spent; <see cref="NuanceLabsApiException.RenewsAt"/> says when they renew.</summary>
	public static string CreditsSpent { get; } = "credits_spent";

	/// <summary>429: no capacity can take the conversation within a few seconds.</summary>
	public static string CapacityUnavailable { get; } = "capacity_unavailable";

	/// <summary>503: too many conversations are starting at once.</summary>
	public static string Busy { get; } = "busy";

	/// <summary>503: the conversation could not be started or ended right now.</summary>
	public static string Unavailable { get; } = "unavailable";

	/// <summary>503: Nuance is under maintenance.</summary>
	public static string Maintenance { get; } = "maintenance";
}
