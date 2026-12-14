using System.Text;
using System.Text.Json;
using NuanceLabs.Api.Models.SessionTokens;
using NuanceLabs.Api.Realtime;

namespace NuanceLabs.Api.Test.Realtime;

public class RtCommandTests
{
	[Fact]
	public void ResponseCreate_SendsTheInstructions()
		=> new ResponseCreateCommand { EventId = "c1", Response = new ResponseCreateOptions { Instructions = "Say hi" } }.ToJson()
			.Should().Be("""{"type":"response.create","event_id":"c1","response":{"instructions":"Say hi"}}""");

	[Fact]
	public void ResponseCreate_WithNothing_SendsOnlyTheType()
		=> new ResponseCreateCommand().ToJson().Should().Be("""{"type":"response.create"}""");

	[Fact]
	public void ResponseItemCreate_SendsAUserMessage()
		=> new ResponseItemCreateCommand { Item = ResponseItemInput.UserMessage("hello") }.ToJson()
			.Should().Be("""{"type":"response.item.create","item":{"type":"message","role":"user","content":"hello"}}""");

	[Fact]
	public void ResponseItemCreate_SendsAFunctionCallOutput()
		=> new ResponseItemCreateCommand { Item = ResponseItemInput.FunctionCallOutput("c1", "{\"ok\":true}") }.ToJson()
			.Should().Be("""{"type":"response.item.create","item":{"type":"function_call_output","call_id":"c1","output":"{\u0022ok\u0022:true}"}}""");

	[Theory]
	[InlineData(true, "true")]
	[InlineData(false, "false")]
	public void ResponseItemCreate_FunctionCallOutputCanAskForAReply(bool reply, string wire)
		=> new ResponseItemCreateCommand { Item = ResponseItemInput.FunctionCallOutput("c1", "o", reply) }.ToJson()
			.Should().Be($$$"""{"type":"response.item.create","item":{"type":"function_call_output","call_id":"c1","output":"o","reply":{{{wire}}}}}""");

	[Theory]
	[InlineData(typeof(SessionThinkingAppendCommand), "session.thinking.append")]
	[InlineData(typeof(SessionInstructionsAppendCommand), "session.instructions.append")]
	[InlineData(typeof(SessionCommentaryAppendCommand), "session.commentary.append")]
	public void AppendCommands_AlwaysWriteANullDelegationId(Type type, string wire)
	{
		var command = (AppendCommand)Activator.CreateInstance(type)!;
		var json = Create(type, new() { ["Content"] = "c" }).ToJson();

		command.Type.Should().Be(wire);
		json.Should().Be($$"""{"type":"{{wire}}","delegation_id":null,"content":"c"}""");
	}

	[Fact]
	public void AppendCommands_CarryADelegationIdAndWhileSpeaking()
		=> new SessionThinkingAppendCommand { EventId = "e", DelegationId = "d1", Content = "c", WhileSpeaking = AppendWhileSpeaking.Revise }.ToJson()
			.Should().Be("""{"type":"session.thinking.append","event_id":"e","delegation_id":"d1","content":"c","while_speaking":"revise"}""");

	[Fact]
	public void AppendCommands_CanFinishWhatIsBeingSaid()
		=> new SessionInstructionsAppendCommand { Content = "c", WhileSpeaking = AppendWhileSpeaking.Finish }.ToJson()
			.Should().Be("""{"type":"session.instructions.append","delegation_id":null,"content":"c","while_speaking":"finish"}""");

	[Fact]
	public void FloorHold_WithNothing_SendsOnlyTheType()
		=> new SessionFloorHoldCommand().ToJson().Should().Be("""{"type":"session.floor.hold"}""");

	[Fact]
	public void FloorHold_SendsEveryOption()
		=> new SessionFloorHoldCommand { Seconds = 30, Reason = "thinking", EndsOnSpeech = false }.ToJson()
			.Should().Be("""{"type":"session.floor.hold","seconds":30,"reason":"thinking","ends_on_speech":false}""");

	[Theory]
	[InlineData(typeof(SessionFloorReleaseCommand), "session.floor.release")]
	[InlineData(typeof(SessionOutputAudioInterruptCommand), "session.output_audio.interrupt")]
	[InlineData(typeof(SessionInputAudioMuteCommand), "session.input_audio.mute")]
	[InlineData(typeof(SessionInputAudioUnmuteCommand), "session.input_audio.unmute")]
	[InlineData(typeof(SessionCloseCommand), "session.close")]
	public void PayloadFreeCommands_SendOnlyTheirType(Type type, string wire)
	{
		var command = (RealtimeCommand)Activator.CreateInstance(type)!;

		command.ToJson().Should().Be($$"""{"type":"{{wire}}"}""");
		Encoding.UTF8.GetString(command.ToUtf8Json()).Should().Be(command.ToJson());
	}

	[Fact]
	public void SessionUpdate_SendsTheDelegation()
		=> new SessionUpdateCommand { Session = new SessionUpdateOptions { Delegation = new DelegationSetup { Type = DelegationType.None } } }.ToJson()
			.Should().Be("""{"type":"session.update","session":{"delegation":{"type":"none"}}}""");

	[Fact]
	public void ClockSyncPong_SendsAllFour()
		=> new ClockSyncPongCommand { EventId = "p", Seq = 1, T0 = 2, T1 = 3.5, T2 = 4 }.ToJson()
			.Should().Be("""{"type":"clock_sync_pong","event_id":"p","seq":1,"t0":2,"t1":3.5,"t2":4}""");

	[Fact]
	public void Commands_StayWithinThePacketLimit()
		=> JsonSerializer.SerializeToUtf8Bytes(new SessionCloseCommand(), NuanceLabsJson.Options).Length.Should().BeLessThan(RealtimeProtocol.MaxSentPacketBytes);

	private static AppendCommand Create(Type type, Dictionary<string, string> values)
	{
		var json = JsonSerializer.Serialize(values.ToDictionary(p => ToSnake(p.Key), p => p.Value));
		return (AppendCommand)JsonSerializer.Deserialize(json, type, NuanceLabsJson.Options)!;
	}

	private static string ToSnake(string name) => name.ToLowerInvariant();
}
