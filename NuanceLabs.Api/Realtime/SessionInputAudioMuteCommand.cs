namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>session.input_audio.mute</c>: makes the persona hear the microphone as silence while your page keeps publishing it.
/// While muted, the user cannot cut the persona off or end a turn.
/// </summary>
public sealed class SessionInputAudioMuteCommand() : RealtimeCommand("session.input_audio.mute");
