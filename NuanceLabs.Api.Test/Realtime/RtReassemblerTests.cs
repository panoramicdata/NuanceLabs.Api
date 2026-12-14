using System.Text.Json;
using NuanceLabs.Api.Realtime;

namespace NuanceLabs.Api.Test.Realtime;

public class RtReassemblerTests
{
	private static string Part(int index, int count, string text)
		=> JsonSerializer.Serialize(new { type = "message.part", id = "m", index, count, text });

	private const string Whole = """{"type":"info","code":"joined"}""";

	[Fact]
	public void WholeEvents_PassThrough()
		=> new MessagePartReassembler().Accept(Whole).Should().BeOfType<InfoEvent>();

	[Fact]
	public void SeveralParts_AreJoinedWhenTheLastArrives()
	{
		var r = new MessagePartReassembler();

		r.Accept(Part(0, 3, Whole[..10])).Should().BeNull();
		r.Accept(Part(1, 3, Whole[10..20])).Should().BeNull();
		r.Accept(Part(2, 3, Whole[20..])).Should().BeOfType<InfoEvent>().Which.Code.Should().Be("joined");
	}

	[Fact]
	public void ASinglePart_IsJoinedAtOnce()
		=> new MessagePartReassembler().Accept(Part(0, 1, Whole)).Should().BeOfType<InfoEvent>();

	[Fact]
	public void APartWithNoText_CountsAsEmpty()
		=> new MessagePartReassembler().Accept("""{"type":"message.part","index":0,"count":1}""").Should().BeNull();

	[Fact]
	public void AnOutOfOrderPart_DropsTheEventBeingJoined()
	{
		var r = new MessagePartReassembler();

		r.Accept(Part(0, 3, Whole[..10])).Should().BeNull();
		r.Accept(Part(2, 3, Whole[20..])).Should().BeNull();
		r.Accept(Part(1, 3, Whole[10..20])).Should().BeNull("the series was dropped");
	}

	[Fact]
	public void APartThatIsNotTheFirst_WithNothingHeld_IsDropped()
		=> new MessagePartReassembler().Accept(Part(1, 2, "x")).Should().BeNull();

	[Fact]
	public void AnotherMessageBetweenParts_DropsTheEventBeingJoined()
	{
		var r = new MessagePartReassembler();

		r.Accept(Part(0, 2, Whole[..10])).Should().BeNull();
		r.Accept("""{"type":"session.quiet.started"}""").Should().BeOfType<QuietStartedEvent>();
		r.Accept(Part(1, 2, Whole[10..])).Should().BeNull();
	}

	[Fact]
	public void APartZero_AlwaysStartsAFreshEvent()
	{
		var r = new MessagePartReassembler();

		r.Accept(Part(0, 2, "abandoned")).Should().BeNull();
		r.Accept(Part(0, 2, Whole[..10])).Should().BeNull();
		r.Accept(Part(1, 2, Whole[10..])).Should().BeOfType<InfoEvent>();
	}

	[Fact]
	public void JoinedTextThatIsNotAnEvent_YieldsNothing()
	{
		var r = new MessagePartReassembler();

		r.Accept(Part(0, 2, "{not")).Should().BeNull();
		r.Accept(Part(1, 2, " json")).Should().BeNull();
		r.Accept(Whole).Should().BeOfType<InfoEvent>("the reassembler is ready again");
	}

	[Fact]
	public void Accept_RefusesNull_AndNonObjects()
	{
		var r = new MessagePartReassembler();

		((Action)(() => r.Accept((RealtimeEvent)null!))).Should().Throw<ArgumentNullException>();
		((Action)(() => r.Accept("[1]"))).Should().Throw<JsonException>();
	}
}
