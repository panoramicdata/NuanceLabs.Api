using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.Conversations;

/// <summary>The persona has started the conversation (<c>started</c>). Sent again if its time limit changes.</summary>
public sealed class StartedSessionEvent : SessionEvent
{
	/// <summary>
	/// How long the conversation may run, from when this answer arrived, in seconds (<c>seconds_remaining</c>);
	/// <see langword="null"/> when it has no time limit.
	/// </summary>
	[JsonPropertyName("seconds_remaining")]
	public int? SecondsRemaining { get; init; }
}
