namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>session.thinking.append</c>: background, such as a tap or what the screen shows. The persona may mention it or not. It
/// does not make the persona speak; send a <see cref="ResponseCreateCommand"/> after it if you need a reply.
/// </summary>
public sealed class SessionThinkingAppendCommand() : AppendCommand("session.thinking.append");
