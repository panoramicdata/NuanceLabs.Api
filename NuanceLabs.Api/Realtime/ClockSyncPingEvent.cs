using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>clock_sync_ping</c>, on the <see cref="RealtimeProtocol.ClockSyncTopic"/> topic: before the conversation starts, Nuance
/// sends pings and waits up to half a second for each reply. Answer each at once, reliably on the same topic, with
/// <see cref="CreatePong(double, double)"/>.
/// </summary>
public sealed class ClockSyncPingEvent : RealtimeEvent
{
	/// <summary>The ping's sequence number (<c>seq</c>), to copy into the pong.</summary>
	[JsonPropertyName("seq")]
	public long Seq { get; init; }

	/// <summary>When Nuance sent the ping, in Unix seconds (<c>t0</c>), to copy into the pong.</summary>
	[JsonPropertyName("t0")]
	public double T0 { get; init; }

	/// <summary>Builds the reply: this ping's <see cref="Seq"/> and <see cref="T0"/>, with the two times you took.</summary>
	/// <param name="receivedAt">When the ping arrived, in Unix seconds (<c>t1</c>).</param>
	/// <param name="sentAt">When you reply, in Unix seconds (<c>t2</c>).</param>
	/// <returns>The pong to send.</returns>
	public ClockSyncPongCommand CreatePong(double receivedAt, double sentAt)
		=> new() { Seq = Seq, T0 = T0, T1 = receivedAt, T2 = sentAt };
}
