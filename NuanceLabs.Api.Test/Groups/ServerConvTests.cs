using System.Net;
using NuanceLabs.Api.Models.Conversations;
using NuanceLabs.Api.Test.Support;

namespace NuanceLabs.Api.Test.Groups;

public class ServerConvTests
{
	private static readonly Guid Id = Guid.Parse("11111111-2222-3333-4444-555555555555");
	private const string State = """{"id":"11111111-2222-3333-4444-555555555555","status":"connected","created_at":"2026-12-14T09:00:00Z","started_at":"2026-12-14T09:00:05Z","x":1}""";
	private const string Transcript = """{"turns":[{"role":"assistant","content":"Hi there","start":0.5,"end":1.75,"words":[{"text":"Hi","offset":0,"start":0.5,"end":0.75},{"text":"there","offset":3,"start":0.8,"end":1.75}]}]}""";

	[Fact]
	public async Task ListActiveAsync_GetsTheActiveConversations()
	{
		var call = await TestClient.CaptureAsync((c, ct) => c.Conversations.ListActiveAsync(ct), """{"items":[]}""");

		call.ShouldBe(HttpMethod.Get, "/conversations/active");
	}

	[Fact]
	public async Task ListActiveAsync_ReadsEveryField()
	{
		var result = await TestClient.ReadAsync((c, ct) => c.Conversations.ListActiveAsync(ct), $$"""{"items":[{{State}}]}""");

		var item = result.Items.Should().ContainSingle().Subject;
		item.Id.Should().Be(Id);
		item.Status.Should().Be(ConversationStatus.Connected);
		item.CreatedAt.Should().Be(DateTimeOffset.Parse("2026-12-14T09:00:00Z", System.Globalization.CultureInfo.InvariantCulture));
		item.StartedAt.Should().Be(DateTimeOffset.Parse("2026-12-14T09:00:05Z", System.Globalization.CultureInfo.InvariantCulture));
		item.AdditionalProperties.Should().ContainKey("x");
	}

	[Fact]
	public async Task ListActiveAsync_IsAllowedWhenReadOnly()
		=> (await ReadWhenReadOnlyAsync((c, ct) => c.Conversations.ListActiveAsync(ct), """{"items":[]}""")).Items.Should().BeEmpty();

	[Fact]
	public async Task GetTranscriptAsync_GetsTheTranscript()
	{
		var call = await TestClient.CaptureAsync((c, ct) => c.Conversations.GetTranscriptAsync(Id, ct), Transcript);

		call.ShouldBe(HttpMethod.Get, "/conversation/11111111-2222-3333-4444-555555555555/transcript");
	}

	[Fact]
	public async Task GetTranscriptAsync_ReadsTurnsAndWords()
	{
		var transcript = await TestClient.ReadAsync((c, ct) => c.Conversations.GetTranscriptAsync(Id, ct), Transcript);

		var turn = transcript!.Turns.Should().ContainSingle().Subject;
		turn.Role.Should().Be("assistant");
		turn.Content.Should().Be("Hi there");
		turn.Start.Should().Be(0.5);
		turn.End.Should().Be(1.75);
		turn.Words.Should().HaveCount(2);
		turn.Words[1].Text.Should().Be("there");
		turn.Words[1].Offset.Should().Be(3);
		turn.Words[1].Start.Should().Be(0.8);
		turn.Words[1].End.Should().Be(1.75);
	}

	[Fact]
	public async Task GetTranscriptAsync_ReadsNullAsNotReadyYet()
		=> (await TestClient.ReadAsync((c, ct) => c.Conversations.GetTranscriptAsync(Id, ct), "null")).Should().BeNull();

	[Fact]
	public async Task GetTranscriptAsync_IsAllowedWhenReadOnly()
		=> (await ReadWhenReadOnlyAsync((c, ct) => c.Conversations.GetTranscriptAsync(Id, ct), Transcript))!.Turns.Should().HaveCount(1);

	[Fact]
	public async Task EndAsync_PostsAnEmptyBodyWithContentLengthZero()
	{
		var call = await TestClient.CaptureAsync((c, ct) => c.Conversations.EndAsync(Id, ct), State);

		call.ShouldBe(HttpMethod.Post, "/conversation/11111111-2222-3333-4444-555555555555/end");
		call.ContentLength.Should().Be(0);
	}

	[Fact]
	public async Task EndAsync_ReadsTheFinalState()
	{
		var state = await TestClient.ReadAsync((c, ct) => c.Conversations.EndAsync(Id, ct), State);

		state.Id.Should().Be(Id);
		state.Status.Should().Be(ConversationStatus.Connected);
	}

	[Fact]
	public Task EndAsync_IsRefusedWhenReadOnly()
		=> ShouldBeRefusedWhenReadOnlyAsync((c, ct) => c.Conversations.EndAsync(Id, ct), "POST", "conversation/11111111-2222-3333-4444-555555555555/end");

	[Fact]
	public async Task EndAsync_MapsNotFound()
	{
		var thrown = await TestClient.ShouldFailAsync((c, ct) => c.Conversations.EndAsync(Id, ct), HttpStatusCode.NotFound, """{"detail":"Conversation not found","code":"not_found"}""", "Conversation not found");

		thrown.Code.Should().Be("not_found");
	}
}
