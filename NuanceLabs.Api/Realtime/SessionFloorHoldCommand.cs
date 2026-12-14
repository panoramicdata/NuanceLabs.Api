using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>session.floor.hold</c>: keeps the persona from speaking up on its own until you send
/// <see cref="SessionFloorReleaseCommand"/>, the hold runs out, or the user speaks. A hold sent with no fields pauses the
/// persona without telling it why, until you release it. A hold does not stop a reply already playing.
/// </summary>
public sealed class SessionFloorHoldCommand() : RealtimeCommand("session.floor.hold")
{
	/// <summary>How long the hold lasts at most (<c>seconds</c>; 1 to 3,600).</summary>
	[JsonPropertyName("seconds")]
	public int? Seconds { get; init; }

	/// <summary>Tells the persona why it is waiting (<c>reason</c>; up to 200 characters).</summary>
	[JsonPropertyName("reason")]
	public string? Reason { get; init; }

	/// <summary>
	/// Whether the user speaking also ends the hold (<c>ends_on_speech</c>). With <see cref="Seconds"/> or
	/// <see cref="Reason"/> it does by default; set <see langword="false"/> to keep the hold going.
	/// </summary>
	[JsonPropertyName("ends_on_speech")]
	public bool? EndsOnSpeech { get; init; }
}
