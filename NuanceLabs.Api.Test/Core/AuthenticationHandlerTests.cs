using System.Net;
using NuanceLabs.Api.Handlers;
using NuanceLabs.Api.Test.Support;

namespace NuanceLabs.Api.Test.Core;

public class AuthenticationHandlerTests
{
	private static CancellationToken Ct => TestContext.Current.CancellationToken;

	[Fact]
	public async Task RequiredHeaders_AreSentOnEveryRequest()
	{
		var stub = new StubHandler();
		stub.Enqueue(HttpStatusCode.OK);
		stub.Enqueue(HttpStatusCode.OK);
		using var client = TestClient.Create(stub);

		await client.For<IProbe>().GetAsync("usage", Ct);
		await client.For<IProbe>().PostAsync("session-tokens", new Dictionary<string, string?>(), Ct);

		stub.Calls.Select(c => c.Auth).Should().AllBe(TestClient.Bearer);
		stub.Calls.Select(c => c.Accept).Should().AllBe("application/json");
		stub.Calls.Select(c => c.UserAgent).Should().AllBe(AuthenticationHandler.DefaultUserAgent);
	}

	[Fact]
	public async Task Credential_NeverTravelsInTheUrl()
	{
		var call = await TestClient.CaptureAsync((c, ct) => c.For<IProbe>().GetAsync("usage?x=1", ct));

		call.Uri.ToString().Should().NotContain(TestClient.ApiKey).And.NotContain("nk_");
	}

	[Fact]
	public void DefaultUserAgent_NamesTheLibraryAndItsVersion()
		=> AuthenticationHandler.DefaultUserAgent.Should().MatchRegex(@"^NuanceLabs\.Api/\d+\.\d+\.\d+$");

	[Fact]
	public async Task UserAgent_CanBeReplaced()
	{
		var stub = TestClient.Stub("{}");
		using var client = TestClient.Create(stub, o => o.UserAgent = " MyApp/2.1 (ops) ");

		await client.For<IProbe>().GetAsync("usage", Ct);

		stub.Calls.Should().ContainSingle().Which.UserAgent.Should().Be("MyApp/2.1 (ops)");
	}

	[Fact]
	public async Task Credential_IsTrimmed()
	{
		var stub = TestClient.Stub("{}");
		using var client = TestClient.Create(stub, o => o.ApiKey = "  nk_spaced ");

		await client.For<IProbe>().GetAsync("usage", Ct);

		stub.Calls.Should().ContainSingle().Which.Auth.Should().Be("Bearer nk_spaced");
	}

	[Fact]
	public async Task CallerHeaders_AreReplaced_NotDuplicated()
	{
		var options = new NuanceLabsServerClientOptions { ApiKey = "the-key" };
		using var harness = new HandlerHarness(new AuthenticationHandler(options));
		harness.Stub.Enqueue(HttpStatusCode.OK);
		using var request = new HttpRequestMessage(HttpMethod.Get, "https://nuancelabs.test/usage");
		request.Headers.TryAddWithoutValidation("Authorization", "Bearer stale-key");
		request.Headers.Accept.ParseAdd("application/xml");
		request.Headers.UserAgent.ParseAdd("Other/1.0");

		using var response = await harness.SendAsync(request);

		var call = harness.Stub.Calls.Should().ContainSingle().Subject;
		call.Auth.Should().Be("Bearer the-key");
		call.Accept.Should().Be("application/json");
		call.UserAgent.Should().Be(AuthenticationHandler.DefaultUserAgent);
	}
}
