using System.Net;

namespace NuanceLabs.Api.IntegrationTest;

/// <summary>Live reads. None of these starts a conversation or spends credits.</summary>
[Collection(NuanceLabsTestGroup.Name)]
public class ReadOnlyLiveTests(NuanceLabsFixture fixture)
{
	private static CancellationToken Ct => TestContext.Current.CancellationToken;

	[Fact]
	public async Task Usage_ReturnsLimitsAndCredits()
	{
		var usage = await fixture.Client.Usage.GetAsync(Ct);

		usage.Limits.Should().NotBeNull();
		usage.Limits!.ConcurrentSessions.Should().BePositive();
		usage.Limits.DailyCredits.Should().BePositive();
		usage.Credits.Should().NotBeNull();
		usage.Credits!.Remaining.Should().BeGreaterThanOrEqualTo(0);
	}

	[Fact]
	public async Task ActiveConversations_ReturnsAList()
	{
		var active = await fixture.Client.Conversations.ListActiveAsync(Ct);

		active.Items.Should().NotBeNull();
	}

	[Fact]
	public async Task UnknownConversation_IsAMappedNotFound()
	{
		var thrown = await fixture.Client.Conversations.Invoking(c => c.GetTranscriptAsync(Guid.NewGuid(), Ct)).Should().ThrowAsync<NuanceLabsApiException>();

		thrown.Which.StatusCode.Should().Be(HttpStatusCode.NotFound);
		thrown.Which.Message.Should().NotBeNullOrWhiteSpace();
	}

	[Fact]
	public async Task ABogusApiKey_IsAMappedUnauthorized()
	{
		using var client = new NuanceLabsClient(fixture.CreateServerOptions(o => o.ApiKey = "nk_invalid"));

		var thrown = await client.Usage.Invoking(u => u.GetAsync(Ct)).Should().ThrowAsync<NuanceLabsApiException>();

		thrown.Which.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
	}

	[Fact]
	public async Task SessionRoutes_RefuseAnApiKey_WithAClientError()
	{
		using var client = new NuanceLabsSessionClient(fixture.CreateSessionOptions(fixture.ApiKey, static _ => { }));

		var thrown = await client.Conversations.Invoking(c => c.GetAsync(Guid.NewGuid(), Ct)).Should().ThrowAsync<NuanceLabsApiException>();

		((int)thrown.Which.StatusCode).Should().BeInRange(400, 499);
	}
}
