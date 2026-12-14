using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>Why a conversation ended (<c>reason</c> of <c>session.closed</c>). An unrecognised value reads as <see cref="Unknown"/>.</summary>
public enum SessionCloseReason
{
	/// <summary>A reason this library does not know.</summary>
	Unknown = 0,

	/// <summary>You sent <c>session.close</c>.</summary>
	[JsonStringEnumMemberName("close_requested")]
	CloseRequested,

	/// <summary>The time limit ran out, at <see cref="SessionDescription.ExpiresAt"/>.</summary>
	[JsonStringEnumMemberName("expired")]
	Expired,

	/// <summary>A safety check ended it for a policy violation; <see cref="SessionClosedEvent.Message"/> is the exact words to show your user.</summary>
	[JsonStringEnumMemberName("content")]
	Content,

	/// <summary>The camera showed only people who look under 18; <see cref="SessionClosedEvent.Message"/> is the exact words to show your user.</summary>
	[JsonStringEnumMemberName("age_check")]
	AgeCheck,

	/// <summary>The persona ended the call after its goodbye, with its <c>end_call</c> tool.</summary>
	[JsonStringEnumMemberName("end_call")]
	EndCall,

	/// <summary>The conversation failed; start a new one with a new token. A conversation your server ended with the end route can also close with this.</summary>
	[JsonStringEnumMemberName("error")]
	Error,

	/// <summary>The connection ended without a <c>session.close</c>.</summary>
	[JsonStringEnumMemberName("connection_lost")]
	ConnectionLost
}
