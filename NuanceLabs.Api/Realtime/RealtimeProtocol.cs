namespace NuanceLabs.Api.Realtime;

/// <summary>
/// The constants of the Nuance Live data channel. The types in the <c>NuanceLabs.Api.Realtime</c> namespace model the JSON
/// messages that travel over the data channel of the LiveKit room a conversation runs in, and nothing else.
/// </summary>
/// <remarks>
/// <para>
/// This library does not implement LiveKit. Joining the room (with the <c>livekit_url</c> and <c>token</c> of the
/// <c>admitted</c> event), publishing the microphone, and sending and receiving data packets are the caller's job, with
/// LiveKit's own library for the platform. These models only read what arrives on the <see cref="DataTopic"/> and
/// <see cref="ClockSyncTopic"/> topics, and write what to send back.
/// </para>
/// <para>Nuance Live is in preview, so events and fields can still change; unknown events and fields are tolerated.</para>
/// </remarks>
public static class RealtimeProtocol
{
	/// <summary>The data topic every conversation event travels on, in both directions.</summary>
	public static string DataTopic { get; } = "nuance_live";

	/// <summary>The data topic of the clock sync pings (inbound) and pongs (outbound).</summary>
	public static string ClockSyncTopic { get; } = "clock-sync";

	/// <summary>The most bytes one data packet you send may carry; a larger event goes as a LiveKit text stream on the same topic.</summary>
	public static int MaxSentPacketBytes { get; } = 64_000;

	/// <summary>The most bytes one data packet you receive carries (15 KiB); a larger event arrives as <see cref="MessagePartEvent"/> packets.</summary>
	public static int MaxReceivedPacketBytes { get; } = 15 * 1024;
}
