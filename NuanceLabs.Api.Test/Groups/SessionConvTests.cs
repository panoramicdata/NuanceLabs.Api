using System.Net;
using NuanceLabs.Api.Models.Conversations;
using NuanceLabs.Api.Test.Support;

namespace NuanceLabs.Api.Test.Groups;

public class SessionConvTests
{
	private static readonly Guid Id = Guid.Parse("11111111-2222-3333-4444-555555555555");
	private const string Path = "/conversation/11111111-2222-3333-4444-555555555555";
	private const string Conv = """{"id":"11111111-2222-3333-4444-555555555555","status":"queued","created_at":"2026-12-14T09:00:00Z","updated_at":"2026-12-14T09:00:01Z","x":1}""";

	[Fact]
	public async Task CreateAsync_PostsTheRequestWithTheSessionToken()
	{
		var request = new CreateConversationRequest { Timezone = "Europe/London", MaxSessionSeconds = 120, EndUserRegion = "GB" };

		var call = await TestClient.CaptureSessionAsync((c, ct) => c.Conversations.CreateAsync(request, ct), Conv);

		call.ShouldBe(
			HttpMethod.Post,
			"/conversation",
			body: """{"timezone":"Europe/London","max_session_seconds":120,"end_user_region":"GB"}""",
			authorization: TestClient.SessionBearer);
	}

	[Fact]
	public async Task CreateAsync_WithNoFields_SendsAnEmptyObject()
	{
		var call = await TestClient.CaptureSessionAsync((c, ct) => c.Conversations.CreateAsync(new CreateConversationRequest(), ct), Conv);

		call.ShouldBe(HttpMethod.Post, "/conversation", body: "{}", authorization: TestClient.SessionBearer);
	}

	[Fact]
	public async Task CreateAsync_ReadsTheConversation()
	{
		var conversation = await TestClient.ReadSessionAsync((c, ct) => c.Conversations.CreateAsync(new CreateConversationRequest(), ct), Conv);

		conversation.Id.Should().Be(Id);
		conversation.Status.Should().Be(ConversationStatus.Queued);
		conversation.CreatedAt.Should().Be(DateTimeOffset.Parse("2026-12-14T09:00:00Z", System.Globalization.CultureInfo.InvariantCulture));
		conversation.UpdatedAt.Should().Be(DateTimeOffset.Parse("2026-12-14T09:00:01Z", System.Globalization.CultureInfo.InvariantCulture));
		conversation.AdditionalProperties.Should().ContainKey("x");
	}

	[Fact]
	public Task CreateAsync_IsRefusedWhenReadOnly()
		=> ShouldBeRefusedWhenReadOnlySessionAsync((c, ct) => c.Conversations.CreateAsync(new CreateConversationRequest(), ct), "POST", "conversation");

	[Theory]
	[InlineData("gb")]
	[InlineData("GBR")]
	[InlineData("GB-")]
	[InlineData("GB-ABCD")]
	[InlineData("GB\n")]
	public void EndUserRegion_RefusesWhatIsNotACountryOrSubdivisionCode(string value)
		=> ((Action)(() => _ = new CreateConversationRequest { EndUserRegion = value })).Should().Throw<ArgumentException>().Which.ParamName.Should().Be("EndUserRegion");

	[Theory]
	[InlineData("GB")]
	[InlineData("US-CA")]
	[InlineData("CA-QC1")]
	public void EndUserRegion_AcceptsCountryAndSubdivisionCodes(string value)
		=> new CreateConversationRequest { EndUserRegion = value }.EndUserRegion.Should().Be(value);

	[Theory]
	[InlineData(0)]
	[InlineData(-5)]
	public void MaxSessionSeconds_MustBePositive(int value)
		=> ((Action)(() => _ = new CreateConversationRequest { MaxSessionSeconds = value })).Should().Throw<ArgumentOutOfRangeException>().Which.ParamName.Should().Be("MaxSessionSeconds");

	[Fact]
	public void MaxSessionSeconds_AcceptsOneAndNull()
	{
		new CreateConversationRequest { MaxSessionSeconds = 1 }.MaxSessionSeconds.Should().Be(1);
		new CreateConversationRequest { MaxSessionSeconds = null }.MaxSessionSeconds.Should().BeNull();
	}

	[Fact]
	public async Task GetAsync_GetsTheConversation()
	{
		var call = await TestClient.CaptureSessionAsync((c, ct) => c.Conversations.GetAsync(Id, ct), Conv);

		call.ShouldBe(HttpMethod.Get, Path, authorization: TestClient.SessionBearer);
	}

	[Fact]
	public async Task GetAsync_IsAllowedWhenReadOnly()
		=> (await ReadWhenReadOnlySessionAsync((c, ct) => c.Conversations.GetAsync(Id, ct), Conv)).Id.Should().Be(Id);

	[Fact]
	public async Task GetEventsAsync_SendsAfterAsAQueryParameter()
	{
		var call = await TestClient.CaptureSessionAsync((c, ct) => c.Conversations.GetEventsAsync(Id, 1792529097555620, ct), """{"events":[]}""");

		call.ShouldBe(HttpMethod.Get, Path + "/events", "?after=1792529097555620", authorization: TestClient.SessionBearer);
	}

	[Fact]
	public async Task GetEventsAsync_WithoutAfter_SendsNoQuery()
	{
		var call = await TestClient.CaptureSessionAsync((c, ct) => c.Conversations.GetEventsAsync(Id, null, ct), """{"events":[]}""");

		call.ShouldBe(HttpMethod.Get, Path + "/events", authorization: TestClient.SessionBearer);
	}

	[Fact]
	public async Task GetEventsAsync_ReadsEveryEventKind()
	{
		const string Events = """
			{"events":[
				{"type":"queued","id":1792529097555620,"position":2,"estimated_wait_seconds":30},
				{"type":"preparing","id":2},
				{"type":"admitted","id":3,"livekit_url":"wss://example.test","token":"lk"},
				{"type":"started","id":4,"seconds_remaining":600},
				{"type":"ended","id":5,"reason":"user"},
				{"type":"future","id":6,"a":1}
			]}
			""";

		var events = (await TestClient.ReadSessionAsync((c, ct) => c.Conversations.GetEventsAsync(Id, null, ct), Events)).Events;

		events.Should().HaveCount(6);
		events[0].Should().BeOfType<QueuedSessionEvent>().Which.Should().BeEquivalentTo(new { Type = "queued", Id = 1792529097555620, Position = 2, EstimatedWaitSeconds = 30 });
		events[1].Should().BeOfType<PreparingSessionEvent>().Which.Id.Should().Be(2);
		events[2].Should().BeOfType<AdmittedSessionEvent>().Which.Should().BeEquivalentTo(new { LivekitUrl = "wss://example.test", Token = "lk" });
		events[3].Should().BeOfType<StartedSessionEvent>().Which.SecondsRemaining.Should().Be(600);
		events[4].Should().BeOfType<EndedSessionEvent>().Which.Reason.Should().Be("user");
		var unknown = events[5].Should().BeOfType<UnknownSessionEvent>().Subject;
		unknown.Type.Should().Be("future");
		unknown.Id.Should().Be(6);
		unknown.Raw.GetProperty("a").GetInt32().Should().Be(1);
	}

	[Fact]
	public async Task GetEventsAsync_IsAllowedWhenReadOnly()
		=> (await ReadWhenReadOnlySessionAsync((c, ct) => c.Conversations.GetEventsAsync(Id, null, ct), """{"events":[]}""")).Events.Should().BeEmpty();

	[Fact]
	public async Task AbandonAsync_PostsAnEmptyBodyWithContentLengthZero()
	{
		var call = await TestClient.CaptureSessionAsync((c, ct) => c.Conversations.AbandonAsync(Id, ct), """{"status":"ended","seconds_remaining":0}""");

		call.ShouldBe(HttpMethod.Post, Path + "/abandon", authorization: TestClient.SessionBearer);
		call.ContentLength.Should().Be(0);
	}

	[Fact]
	public async Task AbandonAsync_ReadsTheQueueState()
	{
		var state = await TestClient.ReadSessionAsync((c, ct) => c.Conversations.AbandonAsync(Id, ct), """{"status":"expired","seconds_remaining":7}""");

		state.Status.Should().Be(ConversationStatus.Expired);
		state.SecondsRemaining.Should().Be(7);
	}

	[Fact]
	public Task AbandonAsync_IsRefusedWhenReadOnly()
		=> ShouldBeRefusedWhenReadOnlySessionAsync((c, ct) => c.Conversations.AbandonAsync(Id, ct), "POST", "conversation/11111111-2222-3333-4444-555555555555/abandon");

	[Fact]
	public async Task Errors_AreMapped()
	{
		var stub = TestClient.Stub("""{"detail":"Busy","code":"busy","retry_after_seconds":5}""", HttpStatusCode.ServiceUnavailable);
		using var client = TestClient.CreateSession(stub);

		var thrown = await client.Conversations.Invoking(c => c.GetAsync(Id, TestContext.Current.CancellationToken)).Should().ThrowAsync<NuanceLabsApiException>();

		thrown.Which.Code.Should().Be(NuanceLabsErrorCodes.Busy);
		thrown.Which.RetryAfter.Should().Be(TimeSpan.FromSeconds(5));
	}
}
