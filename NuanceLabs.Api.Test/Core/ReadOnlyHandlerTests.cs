using System.Net;
using NuanceLabs.Api.Handlers;
using NuanceLabs.Api.Test.Support;

namespace NuanceLabs.Api.Test.Core;

public class ReadOnlyHandlerTests
{
	private const string Base = "https://nuancelabs.test/";

	private static async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path)
	{
		using var harness = new HandlerHarness(new ReadOnlyHandler());
		harness.Stub.Enqueue(HttpStatusCode.OK);
		return await harness.SendAsync(method, Base + path);
	}

	[Theory]
	[InlineData("GET", "usage")]
	[InlineData("GET", "conversations/active")]
	[InlineData("GET", "conversation/0f8fad5b-d9cb-469f-a165-70867728950e/events?after=0")]
	[InlineData("HEAD", "usage")]
	public async Task Allows_Reads(string method, string path)
	{
		using var response = await SendAsync(new HttpMethod(method), path);

		response.StatusCode.Should().Be(HttpStatusCode.OK);
	}

	[Theory]
	[InlineData("POST", "session-tokens")]
	[InlineData("POST", "conversation")]
	[InlineData("POST", "conversation/0f8fad5b-d9cb-469f-a165-70867728950e/end")]
	[InlineData("POST", "conversation/0f8fad5b-d9cb-469f-a165-70867728950e/abandon")]
	[InlineData("PUT", "conversation/x")]
	[InlineData("DELETE", "conversation/x")]
	[InlineData("PATCH", "conversation/x")]
	[InlineData("OPTIONS", "usage")]
	public async Task Refuses_EverythingElse(string method, string path)
	{
		var act = () => SendAsync(new HttpMethod(method), path + "?secret=1");

		var thrown = await act.Should().ThrowAsync<NuanceLabsReadOnlyException>();
		thrown.Which.Method.Should().Be(method);
		thrown.Which.Path.Should().Be(Base + path);
		thrown.Which.Message.Should().Be($"The NuanceLabs client is read-only and refused {method} {Base + path}.");
	}

	[Fact]
	public async Task Client_IsReadOnly_RefusesBeforeSending()
	{
		var stub = new StubHandler();
		using var client = TestClient.Create(stub, o => o.IsReadOnly = true);

		var act = () => client.For<IProbe>().PostEmptyAsync("conversation/x/end", TestContext.Current.CancellationToken);

		var thrown = await act.Should().ThrowAsync<NuanceLabsReadOnlyException>();
		thrown.Which.Path.Should().Be("https://api.nuancelabs.test/conversation/x/end");
		stub.Calls.Should().BeEmpty();
	}

	[Fact]
	public async Task Client_IsReadOnly_StillReads()
	{
		var stub = TestClient.Stub("""{"id":1}""");
		using var client = TestClient.Create(stub, o => o.IsReadOnly = true);

		var read = await client.For<IProbe>().GetAsync("usage", TestContext.Current.CancellationToken);

		read.Id.Should().Be(1);
		stub.Calls.Should().ContainSingle();
	}

	[Fact]
	public async Task Client_NotReadOnly_SendsWrites()
	{
		var stub = new StubHandler();
		stub.Enqueue(HttpStatusCode.OK);
		using var client = TestClient.Create(stub);

		await client.For<IProbe>().DeleteAsync("conversation/x", TestContext.Current.CancellationToken);

		stub.Calls.Should().ContainSingle().Which.Method.Should().Be(HttpMethod.Delete);
	}
}
