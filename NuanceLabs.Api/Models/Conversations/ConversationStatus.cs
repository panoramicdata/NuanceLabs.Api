using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Conversations;

/// <summary>Where a conversation is in its life. An unrecognised value reads as <see cref="Unknown"/>.</summary>
/// <remarks>
/// <see cref="Created"/>, <see cref="Ready"/> and <see cref="Queued"/> come before a runtime is held for the conversation,
/// <see cref="Admitted"/> once one is, <see cref="Connecting"/> and <see cref="Connected"/> as the browser or app joins, then
/// <see cref="Ended"/>. <see cref="Failed"/> and <see cref="Expired"/> mean it ended without running.
/// </remarks>
public enum ConversationStatus
{
	/// <summary>A status this library does not know.</summary>
	Unknown = 0,

	/// <summary>The conversation was created.</summary>
	[JsonStringEnumMemberName("created")]
	Created,

	/// <summary>The conversation is ready, before a runtime is held for it.</summary>
	[JsonStringEnumMemberName("ready")]
	Ready,

	/// <summary>The conversation is waiting, before a runtime is held for it.</summary>
	[JsonStringEnumMemberName("queued")]
	Queued,

	/// <summary>A runtime is held for the conversation.</summary>
	[JsonStringEnumMemberName("admitted")]
	Admitted,

	/// <summary>The browser or app is joining the room.</summary>
	[JsonStringEnumMemberName("connecting")]
	Connecting,

	/// <summary>The browser or app is in the room.</summary>
	[JsonStringEnumMemberName("connected")]
	Connected,

	/// <summary>The conversation is over.</summary>
	[JsonStringEnumMemberName("ended")]
	Ended,

	/// <summary>The conversation ended without running, because it failed.</summary>
	[JsonStringEnumMemberName("failed")]
	Failed,

	/// <summary>The conversation ended without running, because it expired.</summary>
	[JsonStringEnumMemberName("expired")]
	Expired
}
