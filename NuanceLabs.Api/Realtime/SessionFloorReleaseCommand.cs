namespace NuanceLabs.Api.Realtime;

/// <summary><c>session.floor.release</c>: lets the persona speak up on its own again after <see cref="SessionFloorHoldCommand"/>.</summary>
public sealed class SessionFloorReleaseCommand() : RealtimeCommand("session.floor.release");
