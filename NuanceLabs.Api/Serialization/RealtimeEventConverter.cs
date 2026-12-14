using NuanceLabs.Api.Realtime;

namespace NuanceLabs.Api.Serialization;

/// <summary>Reads a <see cref="RealtimeEvent"/> as the class its <c>type</c> names, or as <see cref="UnknownRealtimeEvent"/>.</summary>
internal sealed class RealtimeEventConverter() : EventConverter<RealtimeEvent>(Catalog)
{
	private static readonly EventCatalog<RealtimeEvent> Catalog = new(
		new Dictionary<string, Type>(StringComparer.Ordinal)
		{
			["session.started"] = typeof(SessionStartedEvent),
			["session.input_transcript.delta"] = typeof(InputTranscriptDeltaEvent),
			["session.input_transcript.done"] = typeof(InputTranscriptDoneEvent),
			["session.output_transcript.delta"] = typeof(OutputTranscriptDeltaEvent),
			["session.output_audio.done"] = typeof(OutputAudioDoneEvent),
			["session.delegation.created"] = typeof(DelegationCreatedEvent),
			["response.event"] = typeof(ResponseEvent),
			["session.quiet.started"] = typeof(QuietStartedEvent),
			["session.quiet.ended"] = typeof(QuietEndedEvent),
			["session.thinking.appended"] = typeof(ThinkingAppendedEvent),
			["session.instructions.appended"] = typeof(InstructionsAppendedEvent),
			["session.commentary.appended"] = typeof(CommentaryAppendedEvent),
			["session.input_audio.muted"] = typeof(InputAudioMutedEvent),
			["session.input_audio.unmuted"] = typeof(InputAudioUnmutedEvent),
			["session.updated"] = typeof(SessionUpdatedEvent),
			["session.usage.updated"] = typeof(UsageUpdatedEvent),
			["message.part"] = typeof(MessagePartEvent),
			["error"] = typeof(ErrorEvent),
			["info"] = typeof(InfoEvent),
			["session.closed"] = typeof(SessionClosedEvent),
			["clock_sync_ping"] = typeof(ClockSyncPingEvent)
		},
		static (type, element) => new UnknownRealtimeEvent(type, element));
}
