using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>clock_sync_pong</c>: the reply to a <see cref="ClockSyncPingEvent"/>, sent at once and reliably on the
/// <see cref="RealtimeProtocol.ClockSyncTopic"/> topic (not the data topic). Build it with
/// <see cref="ClockSyncPingEvent.CreatePong(double, double)"/>.
/// </summary>
public sealed class ClockSyncPongCommand() : RealtimeCommand("clock_sync_pong")
{
	/// <summary>The ping's sequence number, copied (<c>seq</c>).</summary>
	[JsonPropertyName("seq")]
	public required long Seq { get; init; }

	/// <summary>The ping's <see cref="ClockSyncPingEvent.T0"/>, copied (<c>t0</c>).</summary>
	[JsonPropertyName("t0")]
	public required double T0 { get; init; }

	/// <summary>When the ping arrived, in Unix seconds (<c>t1</c>).</summary>
	[JsonPropertyName("t1")]
	public required double T1 { get; init; }

	/// <summary>When you reply, in Unix seconds (<c>t2</c>).</summary>
	[JsonPropertyName("t2")]
	public required double T2 { get; init; }
}
