using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>What an append does to a reply that is playing (<c>while_speaking</c>).</summary>
public enum AppendWhileSpeaking
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Let the persona finish the reply as drafted (the default).</summary>
	[JsonStringEnumMemberName("finish")]
	Finish,

	/// <summary>Cut the reply at once and have the persona carry on with the line; the cut reply ends with <see cref="OutputAudioDoneReason.Revised"/>.</summary>
	[JsonStringEnumMemberName("revise")]
	Revise
}
