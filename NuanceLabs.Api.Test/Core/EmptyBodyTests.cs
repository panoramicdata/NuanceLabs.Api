using System.Net;
using NuanceLabs.Api.Handlers;
using NuanceLabs.Api.Test.Support;

namespace NuanceLabs.Api.Test.Core;

/// <summary>
/// The API answers 411 to a POST without <c>Content-Length</c> (<c>POST conversation/{id}/end</c>, <c>.../abandon</c>), so a
/// body-less POST is sent with an explicitly empty body, and still retries.
/// </summary>
public class EmptyBodyTests
{
	private static CancellationToken Ct => TestContext.Current.CancellationToken;

	[Fact]
	public async Task PostWithoutABody_GetsAnEmptyOne()
	{
		using var harness = new HandlerHarness(new EmptyBodyHandler());
		harness.Stub.Enqueue(HttpStatusCode.OK);

		using var response = await harness.SendAsync(HttpMethod.Post, "https://nuancelabs.test/x");

		var call = harness.Stub.Calls.Should().ContainSingle().Subject;
		call.Body.Should().BeEmpty();
		call.ContentLength.Should().Be(0);
		call.ContentType.Should().BeNull();
	}

	[Fact]
	public async Task PostWithABody_IsLeftAlone()
	{
		using var harness = new HandlerHarness(new EmptyBodyHandler());
		harness.Stub.Enqueue(HttpStatusCode.OK);

		using var response = await harness.SendAsync(HttpMethod.Post, "https://nuancelabs.test/x", new StringContent("abc"));

		harness.Stub.Calls.Should().ContainSingle().Which.Body.Should().Be("abc");
	}

	[Fact]
	public async Task ReadsHaveNoBody()
	{
		using var harness = new HandlerHarness(new EmptyBodyHandler());
		harness.Stub.Enqueue(HttpStatusCode.OK);

		using var response = await harness.SendAsync(HttpMethod.Get, "https://nuancelabs.test/x");

		var call = harness.Stub.Calls.Should().ContainSingle().Subject;
		call.Body.Should().BeNull();
		call.ContentLength.Should().BeNull();
	}

	[Fact]
	public async Task ClientPostWithoutABody_SendsContentLengthZero_AndIsStillRetried()
	{
		var stub = new StubHandler();
		stub.Enqueue(HttpStatusCode.ServiceUnavailable);
		stub.Enqueue(HttpStatusCode.OK);
		using var client = TestClient.Create(stub, o => (o.MaxRetries, o.RetryBaseDelay) = (1, TimeSpan.Zero));

		await client.For<IProbe>().PostEmptyAsync("conversation/x/end", Ct);

		stub.Calls.Should().HaveCount(2);
		stub.Calls.Select(c => c.ContentLength).Should().AllBeEquivalentTo(0);
	}
}
