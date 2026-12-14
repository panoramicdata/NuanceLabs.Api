using System.Net;
using NuanceLabs.Api.Test.Support;

namespace NuanceLabs.Api.Test.Core;

public class ClientTests
{
	private static CancellationToken Ct => TestContext.Current.CancellationToken;

	private sealed class TrackingHandler : HttpMessageHandler
	{
		public bool Disposed { get; private set; }

		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			cancellationToken.ThrowIfCancellationRequested();
			return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"id":7}"""), RequestMessage = request });
		}

		protected override void Dispose(bool disposing)
		{
			Disposed = true;
			base.Dispose(disposing);
		}
	}

	[Fact]
	public void ServerConstructors_RequireArguments()
	{
		var options = new NuanceLabsServerClientOptions { ApiKey = "k" };

		((Action)(() => _ = new NuanceLabsClient(null!))).Should().Throw<ArgumentNullException>();
		((Action)(() => _ = new NuanceLabsClient(null!, new StubHandler()))).Should().Throw<ArgumentNullException>();
		((Action)(() => _ = new NuanceLabsClient(options, null!))).Should().Throw<ArgumentNullException>();
	}

	[Fact]
	public void SessionConstructors_RequireArguments()
	{
		var options = new NuanceLabsSessionClientOptions { SessionToken = "t" };

		((Action)(() => _ = new NuanceLabsSessionClient(null!))).Should().Throw<ArgumentNullException>();
		((Action)(() => _ = new NuanceLabsSessionClient(null!, new StubHandler()))).Should().Throw<ArgumentNullException>();
		((Action)(() => _ = new NuanceLabsSessionClient(options, null!))).Should().Throw<ArgumentNullException>();
	}

	[Fact]
	public void Constructors_ValidateOptions()
	{
		((Action)(() => _ = new NuanceLabsClient(new NuanceLabsServerClientOptions()))).Should().Throw<ArgumentException>().Which.ParamName.Should().Be("ApiKey");
		((Action)(() => _ = new NuanceLabsSessionClient(new NuanceLabsSessionClientOptions()))).Should().Throw<ArgumentException>().Which.ParamName.Should().Be("SessionToken");
		((Action)(() => _ = new NuanceLabsClient(new NuanceLabsServerClientOptions { ApiKey = "k\r\nX: y" }, new StubHandler()))).Should().Throw<ArgumentException>();
	}

	[Fact]
	public void Constructors_WithOwnTransport_CreateUsableClients()
	{
		using var server = new NuanceLabsClient(new NuanceLabsServerClientOptions { ApiKey = "k" });
		using var session = new NuanceLabsSessionClient(new NuanceLabsSessionClientOptions { SessionToken = "t" });

		server.BaseAddress.Should().Be(new Uri("https://api.nuancelabs.ai/"));
		session.BaseAddress.Should().Be(new Uri("https://api.nuancelabs.ai/"));
		server.SessionTokens.Should().NotBeNull().And.BeSameAs(server.SessionTokens);
		server.Conversations.Should().NotBeNull().And.BeSameAs(server.Conversations);
		server.Usage.Should().NotBeNull().And.BeSameAs(server.Usage);
		session.Conversations.Should().NotBeNull().And.BeSameAs(session.Conversations);
	}

	[Theory]
	[InlineData("https://api.example.com/v1", "https://api.example.com/v1/")]
	[InlineData("https://api.example.com/v1/", "https://api.example.com/v1/")]
	[InlineData("http://proxy.test/nuance", "http://proxy.test/nuance/")]
	public void BaseAddress_AlwaysEndsWithSlash(string baseUrl, string expected)
	{
		using var client = TestClient.Create(new StubHandler(), o => o.BaseUrl = baseUrl);

		client.BaseAddress.AbsoluteUri.Should().Be(expected);
	}

	[Fact]
	public async Task Requests_KeepThePathPrefix_AndCarryTheBearerCredential()
	{
		var stub = TestClient.Stub("""{"id":1}""");
		using var client = TestClient.Create(stub, o => o.BaseUrl = "https://proxy.test/nuance/api");

		await client.For<IProbe>().GetAsync("usage", Ct);

		stub.Calls[0].Uri.AbsolutePath.Should().Be("/nuance/api/usage");
		stub.Calls[0].Auth.Should().Be(TestClient.Bearer);
	}

	[Fact]
	public async Task SessionRequests_CarryTheSessionToken()
	{
		var stub = TestClient.Stub("""{"id":1}""");
		using var client = TestClient.CreateSession(stub);

		await client.For<IProbe>().GetAsync("conversation/x", Ct);

		stub.Calls[0].Auth.Should().Be(TestClient.SessionBearer);
	}

	[Fact]
	public async Task Requests_NeverPutTheCredentialInTheUrl()
	{
		var stub = TestClient.Stub("""{"id":1}""");
		using var client = TestClient.Create(stub);

		await client.For<IProbe>().GetAsync("usage", Ct);

		stub.Calls[0].Uri.ToString().Should().NotContain(TestClient.ApiKey);
	}

	[Theory]
	[InlineData(HttpStatusCode.Found)]
	[InlineData(HttpStatusCode.MovedPermanently)]
	[InlineData(HttpStatusCode.TemporaryRedirect)]
	public async Task Redirects_AreRaised_NotFollowed(HttpStatusCode status)
	{
		var stub = new StubHandler();
		stub.Enqueue(status, string.Empty, r => r.Headers.Location = new Uri("https://elsewhere.test/collect"));
		using var client = TestClient.Create(stub);

		var act = () => client.For<IProbe>().GetAsync("usage", Ct);

		(await act.Should().ThrowAsync<NuanceLabsApiException>()).Which.StatusCode.Should().Be(status);
		stub.Calls.Should().ContainSingle();
	}

	[Fact]
	public async Task DisposingTheClient_DisposesTheTransport()
	{
		var handler = new TrackingHandler();
		var client = TestClient.Create(handler);
		var probe = client.For<IProbe>();

		(await probe.GetAsync("x", Ct)).Id.Should().Be(7);
		client.Dispose();
		client.Dispose();
		var act = () => probe.GetAsync("x", Ct);

		handler.Disposed.Should().BeTrue();
		await act.Should().ThrowAsync<ObjectDisposedException>();
	}
}
