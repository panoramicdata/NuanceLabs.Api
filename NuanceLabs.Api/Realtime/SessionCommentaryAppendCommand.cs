namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>session.commentary.append</c>: something the persona should tell the user, in its own words, at the next chance. With a
/// <see cref="AppendCommand.DelegationId"/> it is the result of a request your page was handling.
/// </summary>
public sealed class SessionCommentaryAppendCommand() : AppendCommand("session.commentary.append");
