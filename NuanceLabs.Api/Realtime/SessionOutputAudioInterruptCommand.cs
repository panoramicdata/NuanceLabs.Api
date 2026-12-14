namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>session.output_audio.interrupt</c>: stops the persona's reply immediately and throws away the rest. You then get
/// <see cref="OutputAudioDoneEvent"/> with <see cref="OutputAudioDoneReason.Interrupted"/>. Refused with
/// <c>command_refused</c> when the persona is not talking.
/// </summary>
public sealed class SessionOutputAudioInterruptCommand() : RealtimeCommand("session.output_audio.interrupt");
