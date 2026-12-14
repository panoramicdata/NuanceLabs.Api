namespace NuanceLabs.Api.Realtime;

/// <summary><c>session.instructions.append</c>: something the persona should act on, speaking up on its own if it needs to.</summary>
public sealed class SessionInstructionsAppendCommand() : AppendCommand("session.instructions.append");
