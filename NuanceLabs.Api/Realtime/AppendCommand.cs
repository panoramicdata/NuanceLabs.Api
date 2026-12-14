using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// What the three append commands share: a line of information given to the persona without asking it to answer right away.
/// Use <see cref="SessionThinkingAppendCommand"/>, <see cref="SessionInstructionsAppendCommand"/> or
/// <see cref="SessionCommentaryAppendCommand"/>.
/// </summary>
public abstract class AppendCommand : RealtimeCommand
{
	private protected AppendCommand(string type) : base(type)
	{
	}

	/// <summary>
	/// The delegation this reports on (<c>delegation_id</c>), or <see langword="null"/> (the usual case), which is sent as an
	/// explicit JSON <c>null</c>, as the documentation shows. Set it only when your page is handling a request itself
	/// (<see cref="DelegationInfo.Id"/>).
	/// </summary>
	[JsonPropertyName("delegation_id")]
	[JsonIgnore(Condition = JsonIgnoreCondition.Never)]
	public string? DelegationId { get; init; }

	/// <summary>The line (<c>content</c>; up to 2,000 characters).</summary>
	[JsonPropertyName("content")]
	public required string Content { get; init; }

	/// <summary>What to do to a reply that is playing (<c>while_speaking</c>). Left out, <see cref="AppendWhileSpeaking.Finish"/>.</summary>
	[JsonPropertyName("while_speaking")]
	public AppendWhileSpeaking? WhileSpeaking { get; init; }
}
