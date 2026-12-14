namespace NuanceLabs.Api.Realtime;

/// <summary><c>session.input_audio.unmute</c>: undoes <see cref="SessionInputAudioMuteCommand"/>.</summary>
public sealed class SessionInputAudioUnmuteCommand() : RealtimeCommand("session.input_audio.unmute");
