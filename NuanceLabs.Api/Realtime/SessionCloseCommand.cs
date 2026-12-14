namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>session.close</c>: hangs up. The persona answers with <see cref="SessionClosedEvent"/> and
/// <see cref="SessionCloseReason.CloseRequested"/>; leave the room after it, or after <c>ended</c> on the events route if
/// that comes first.
/// </summary>
public sealed class SessionCloseCommand() : RealtimeCommand("session.close");
