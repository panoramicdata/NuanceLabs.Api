using NuanceLabs.Api.Models.Conversations;
using NuanceLabs.Api.Models.SessionTokens;

namespace NuanceLabs.Api.IntegrationTest;

/// <summary>
/// The one live write cycle. It mints a session token, creates a conversation with it, abandons the conversation at once and
/// never joins LiveKit, so no audio or video is produced. It may use a few credits. Whatever happens, the conversation is
/// ended through the server route afterwards.
/// </summary>
[Collection(NuanceLabsTestGroup.Name)]
public class WriteCycleLiveTests(NuanceLabsFixture fixture)
{
	private static CancellationToken Ct => TestContext.Current.CancellationToken;

	[Fact]
	public async Task MintCreateInspectAbandon_LeavesNothingActive()
	{
		using var server = new NuanceLabsClient(fixture.CreateServerOptions(o => o.IsReadOnly = false));
		var token = await server.SessionTokens.CreateAsync(
			new CreateSessionTokenRequest
			{
				Personality = new PersonalityChoice { SystemPrompt = "You are a test persona. Reply with the word ok." },
				EndUserId = "nuancelabs-api-test"
			},
			Ct);
		token.Token.Should().NotBeNullOrWhiteSpace();

		using var session = new NuanceLabsSessionClient(fixture.CreateSessionOptions(token.Token!, o => o.IsReadOnly = false));
		Guid? conversationId = null;
		try
		{
			var created = await session.Conversations.CreateAsync(new CreateConversationRequest(), Ct);
			conversationId = created.Id;
			created.Id.Should().NotBeEmpty();

			var fetched = await session.Conversations.GetAsync(created.Id, Ct);
			fetched.Id.Should().Be(created.Id);

			using var shortWait = CancellationTokenSource.CreateLinkedTokenSource(Ct);
			shortWait.CancelAfter(TimeSpan.FromSeconds(10));
			var events = await session.Conversations.GetEventsAsync(created.Id, null, shortWait.Token);
			events.Events.Should().NotBeNull();

			var abandoned = await session.Conversations.AbandonAsync(created.Id, Ct);
			abandoned.Status.Should().NotBe(ConversationStatus.Unknown);
		}
		finally
		{
			if (conversationId is { } id)
			{
				await EndQuietlyAsync(server, id);
			}
		}

		var active = await server.Conversations.ListActiveAsync(Ct);
		active.Items.Select(i => i.Id).Should().NotContain(conversationId!.Value);
	}

	private static async Task EndQuietlyAsync(NuanceLabsClient server, Guid id)
	{
		try
		{
			await server.Conversations.EndAsync(id, CancellationToken.None);
		}
		catch (NuanceLabsApiException)
		{
			// Already ended or abandoned: the cleanup has nothing left to do.
		}
	}
}
