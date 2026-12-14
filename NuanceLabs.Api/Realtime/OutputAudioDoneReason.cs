using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>Why a reply ended (<c>reason</c> of <c>session.output_audio.done</c>). An unrecognised value reads as <see cref="Unknown"/>.</summary>
public enum OutputAudioDoneReason
{
	/// <summary>A reason this library does not know.</summary>
	Unknown = 0,

	/// <summary>The persona finished what it had to say.</summary>
	[JsonStringEnumMemberName("completed")]
	Completed,

	/// <summary>
	/// The reply was cut short: the user spoke over it, you sent <c>session.output_audio.interrupt</c>, Nuance stopped it, or
	/// the conversation closed.
	/// </summary>
	[JsonStringEnumMemberName("interrupted")]
	Interrupted,

	/// <summary>Your append with <c>while_speaking: "revise"</c> cut it, and the next reply continues from where it was cut.</summary>
	[JsonStringEnumMemberName("revised")]
	Revised
}
