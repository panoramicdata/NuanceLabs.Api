using System.Text;
using System.Text.Json;
using NuanceLabs.Api.Realtime;

namespace NuanceLabs.Api.Test.Realtime;

public class RtEventTests
{
	private static T Read<T>(string json)
		where T : RealtimeEvent
	{
		var result = RealtimeEvents.Read(json).Should().BeOfType<T>().Subject;
		result.AdditionalProperties.Should().BeEmpty("every field of the documented payload is modelled");
		return result;
	}

	[Fact]
	public void SessionStarted_ReadsTheSession()
	{
		var e = Read<SessionStartedEvent>("""{"type":"session.started","event_id":"e1","session":{"expires_at":"2026-12-14T10:00:00Z","delegation":{"type":"client"},"runtime_tools":{"end_call":true}}}""");

		e.Type.Should().Be("session.started");
		e.EventId.Should().Be("e1");
		e.Session!.ExpiresAt.Should().Be(DateTimeOffset.Parse("2026-12-14T10:00:00Z", System.Globalization.CultureInfo.InvariantCulture));
		e.Session.Delegation!.Value.GetProperty("type").GetString().Should().Be("client");
		e.Session.RuntimeTools!.Value.GetProperty("end_call").GetBoolean().Should().BeTrue();
	}

	[Fact]
	public void InputTranscriptDelta_ReadsTheDelta()
		=> Read<InputTranscriptDeltaEvent>("""{"type":"session.input_transcript.delta","event_id":"e2","delta":"hel"}""").Delta.Should().Be("hel");

	[Fact]
	public void OutputTranscriptDelta_ReadsTheDeltaAndTiming()
	{
		var e = Read<OutputTranscriptDeltaEvent>("""{"type":"session.output_transcript.delta","event_id":"e3","delta":"hi","start_ms":100,"end_ms":250}""");

		e.Delta.Should().Be("hi");
		e.StartMs.Should().Be(100);
		e.EndMs.Should().Be(250);
	}

	[Fact]
	public void InputTranscriptDone_ReadsWhatItReplaces()
		=> Read<InputTranscriptDoneEvent>("""{"type":"session.input_transcript.done","replaces_event_id":"e2"}""").ReplacesEventId.Should().Be("e2");

	[Theory]
	[InlineData("completed", OutputAudioDoneReason.Completed)]
	[InlineData("interrupted", OutputAudioDoneReason.Interrupted)]
	[InlineData("revised", OutputAudioDoneReason.Revised)]
	public void OutputAudioDone_ReadsTheReason(string wire, OutputAudioDoneReason expected)
		=> Read<OutputAudioDoneEvent>($$"""{"type":"session.output_audio.done","reason":"{{wire}}"}""").Reason.Should().Be(expected);

	[Fact]
	public void DelegationCreated_ReadsTheDelegation()
	{
		var d = Read<DelegationCreatedEvent>("""{"type":"session.delegation.created","delegation":{"id":"d1","type":"client","target":"responses"}}""").Delegation!;

		d.Id.Should().Be("d1");
		d.Type.Should().Be("client");
		d.Target.Should().Be("responses");
	}

	[Fact]
	public void ResponseEvent_ReadsAFunctionCallItem()
	{
		var e = Read<ResponseEvent>("""
			{"type":"response.event","delegation_id":"d1","event":{"type":"response.output_item.done","item_id":"it1","item":{"type":"function_call","call_id":"c1","name":"lookup","arguments":"{}","role":"assistant","phase":"final","content":[{"type":"output_text","text":"hi"}]}}}
			""");

		e.DelegationId.Should().Be("d1");
		e.Event!.Type.Should().Be("response.output_item.done");
		e.Event.ItemId.Should().Be("it1");
		var item = e.Event.Item!;
		item.Type.Should().Be("function_call");
		item.CallId.Should().Be("c1");
		item.Name.Should().Be("lookup");
		item.Arguments.Should().Be("{}");
		item.Role.Should().Be("assistant");
		item.Phase.Should().Be("final");
		item.Content.Should().ContainSingle().Which.Should().BeEquivalentTo(new { Type = "output_text", Text = "hi" });
	}

	[Fact]
	public void ResponseEvent_ReadsAFailedResponse()
	{
		var response = Read<ResponseEvent>("""{"type":"response.event","event":{"type":"response.failed","response":{"id":"r1","status":"failed","error":{"code":"boom"}}}}""").Event!.Response!;

		response.Id.Should().Be("r1");
		response.Status.Should().Be("failed");
		response.Error!.Code.Should().Be("boom");
	}

	[Theory]
	[InlineData("session.quiet.started", typeof(QuietStartedEvent))]
	[InlineData("session.quiet.ended", typeof(QuietEndedEvent))]
	[InlineData("session.thinking.appended", typeof(ThinkingAppendedEvent))]
	[InlineData("session.instructions.appended", typeof(InstructionsAppendedEvent))]
	[InlineData("session.commentary.appended", typeof(CommentaryAppendedEvent))]
	[InlineData("session.input_audio.muted", typeof(InputAudioMutedEvent))]
	[InlineData("session.input_audio.unmuted", typeof(InputAudioUnmutedEvent))]
	[InlineData("session.updated", typeof(SessionUpdatedEvent))]
	[InlineData("session.usage.updated", typeof(UsageUpdatedEvent))]
	public void PayloadFreeEvents_ReadAsTheirOwnClass(string type, Type expected)
	{
		var e = RealtimeEvents.Read($$"""{"type":"{{type}}","event_id":"p"}""");

		e.Should().BeOfType(expected);
		e.Type.Should().Be(type);
		e.EventId.Should().Be("p");
	}

	[Fact]
	public void MessagePart_ReadsItsFields()
	{
		var e = Read<MessagePartEvent>("""{"type":"message.part","id":"m1","index":1,"count":3,"text":"abc"}""");

		e.Id.Should().Be("m1");
		e.Index.Should().Be(1);
		e.Count.Should().Be(3);
		e.Text.Should().Be("abc");
	}

	[Fact]
	public void Error_ReadsEveryField()
	{
		var error = Read<ErrorEvent>("""{"type":"error","error":{"type":"invalid_request_error","code":"bad","message":"No","param":"x","client_event_id":"c9"}}""").Error!;

		error.Type.Should().Be("invalid_request_error");
		error.Code.Should().Be("bad");
		error.Message.Should().Be("No");
		error.Param.Should().Be("x");
		error.ClientEventId.Should().Be("c9");
	}

	[Fact]
	public void Info_ReadsCodeAndMessage()
	{
		var e = Read<InfoEvent>("""{"type":"info","code":"c","message":"m"}""");

		e.Code.Should().Be("c");
		e.Message.Should().Be("m");
	}

	[Theory]
	[InlineData("close_requested", SessionCloseReason.CloseRequested)]
	[InlineData("expired", SessionCloseReason.Expired)]
	[InlineData("content", SessionCloseReason.Content)]
	[InlineData("age_check", SessionCloseReason.AgeCheck)]
	[InlineData("end_call", SessionCloseReason.EndCall)]
	[InlineData("error", SessionCloseReason.Error)]
	[InlineData("connection_lost", SessionCloseReason.ConnectionLost)]
	public void SessionClosed_ReadsTheReason(string wire, SessionCloseReason expected)
	{
		var e = Read<SessionClosedEvent>($$"""{"type":"session.closed","reason":"{{wire}}","message":"bye"}""");

		e.Reason.Should().Be(expected);
		e.Message.Should().Be("bye");
	}

	[Fact]
	public void ClockSyncPing_ReadsAndAnswersWithAPong()
	{
		var ping = Read<ClockSyncPingEvent>("""{"type":"clock_sync_ping","seq":9000000000,"t0":12.5}""");

		ping.Seq.Should().Be(9000000000);
		ping.T0.Should().Be(12.5);
		ping.CreatePong(13.0, 13.25).ToJson().Should().Be("""{"type":"clock_sync_pong","seq":9000000000,"t0":12.5,"t1":13,"t2":13.25}""");
	}

	[Fact]
	public void UnknownTypes_KeepTheirRawJson()
	{
		var e = RealtimeEvents.Read("""{"type":"session.future","event_id":"f","x":[1]}""").Should().BeOfType<UnknownRealtimeEvent>().Subject;

		e.Type.Should().Be("session.future");
		e.Raw.GetProperty("x")[0].GetInt32().Should().Be(1);
	}

	[Fact]
	public void MissingOrNonStringType_ReadsAsUnknownWithAnEmptyType()
	{
		RealtimeEvents.Read("{}").Type.Should().BeEmpty();
		RealtimeEvents.Read("""{"type":5}""").Should().BeOfType<UnknownRealtimeEvent>().Which.Type.Should().BeEmpty();
	}

	[Fact]
	public void AKnownTypeWithAWrongShapedField_ReadsAsUnknownKeepingTheJson()
	{
		var e = RealtimeEvents.Read("""{"type":"message.part","index":"not a number"}""").Should().BeOfType<UnknownRealtimeEvent>().Subject;

		e.Type.Should().Be("message.part");
		e.Raw.GetProperty("index").GetString().Should().Be("not a number");
	}

	[Fact]
	public void UnknownFields_AreKeptInAdditionalProperties()
		=> RealtimeEvents.Read("""{"type":"session.quiet.started","novel":1}""").AdditionalProperties.Should().ContainKey("novel");

	[Fact]
	public void Read_FromUtf8Bytes_MatchesReadFromText()
		=> RealtimeEvents.Read(Encoding.UTF8.GetBytes("""{"type":"info","code":"c"}""")).Should().BeOfType<InfoEvent>().Which.Code.Should().Be("c");

	[Theory]
	[InlineData("null")]
	[InlineData("[1]")]
	[InlineData("5")]
	[InlineData("{broken")]
	public void Read_RefusesWhatIsNotAJsonObject(string json)
	{
		((Action)(() => RealtimeEvents.Read(json))).Should().Throw<JsonException>();
		((Action)(() => RealtimeEvents.Read(Encoding.UTF8.GetBytes(json)))).Should().Throw<JsonException>();
		RealtimeEvents.TryRead(json, out var none).Should().BeFalse();
		none.Should().BeNull();
	}

	[Fact]
	public void Read_RefusesNull_AndTryReadReportsIt()
	{
		((Action)(() => RealtimeEvents.Read((string)null!))).Should().Throw<ArgumentNullException>();
		((Action)(() => RealtimeEvents.Read(ReadOnlySpan<byte>.Empty))).Should().Throw<JsonException>();
		RealtimeEvents.TryRead(null, out _).Should().BeFalse();
	}

	[Fact]
	public void TryRead_ReturnsTheEvent()
	{
		RealtimeEvents.TryRead("""{"type":"info"}""", out var e).Should().BeTrue();
		e.Should().BeOfType<InfoEvent>();
	}

	[Fact]
	public void Events_WriteBackAsTheirOwnClass()
	{
		var e = RealtimeEvents.Read("""{"type":"info","code":"c"}""");

		JsonSerializer.Serialize(e, NuanceLabsJson.Options).Should().Be("""{"code":"c","type":"info"}""");
	}

	[Fact]
	public void Protocol_ExposesTheDocumentedConstants()
	{
		RealtimeProtocol.DataTopic.Should().Be("nuance_live");
		RealtimeProtocol.ClockSyncTopic.Should().Be("clock-sync");
		RealtimeProtocol.MaxSentPacketBytes.Should().Be(64000);
		RealtimeProtocol.MaxReceivedPacketBytes.Should().Be(15360);
	}
}
