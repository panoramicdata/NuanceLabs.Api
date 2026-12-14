using System.Net;
using System.Net.Http.Headers;
using System.Text;
using NuanceLabs.Api.Test.Support;

namespace NuanceLabs.Api.Test.Core;

/// <summary>The error body's <c>retry_after_seconds</c> stands in for a missing <c>Retry-After</c> header.</summary>
public partial class RetryHandlerTests
{
	/// <summary>A response stream that cannot be rewound, as a real connection's is: it can be read once.</summary>
	private sealed class ReadOnceStream(string text) : Stream
	{
		private readonly MemoryStream _inner = new(Encoding.UTF8.GetBytes(text));

		public override bool CanRead => true;

		public override bool CanSeek => false;

		public override bool CanWrite => false;

		public override long Length => throw new NotSupportedException();

		public override long Position
		{
			get => throw new NotSupportedException();
			set => throw new NotSupportedException();
		}

		public override void Flush()
		{
		}

		public override int Read(byte[] buffer, int offset, int count) => _inner.Read(buffer, offset, count);

		public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

		public override void SetLength(long value) => throw new NotSupportedException();

		public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
	}

	private static HttpResponseMessage StreamedResponse(HttpStatusCode status, string body)
		=> new(status) { Content = new StreamContent(new ReadOnceStream(body)) };

	[Theory]
	[InlineData(HttpStatusCode.TooManyRequests)]
	[InlineData(HttpStatusCode.ServiceUnavailable)]
	public async Task RetryAfterSeconds_InTheBody_IsHonoured_WhenThereIsNoHeader(HttpStatusCode status)
	{
		using var harness = new Harness();
		harness.Stub.Enqueue(status, """{"detail":"busy","code":"busy","retry_after_seconds":4}""");
		harness.Stub.Enqueue(HttpStatusCode.OK);

		using var response = await harness.SendAsync(HttpMethod.Post);

		harness.Delays.Should().Equal(TimeSpan.FromSeconds(4));
		response.StatusCode.Should().Be(HttpStatusCode.OK);
	}

	[Fact]
	public async Task RetryAfterHeader_WinsOverTheBody()
	{
		using var harness = new Harness();
		harness.Stub.Enqueue(HttpStatusCode.TooManyRequests, """{"retry_after_seconds":20}""", r => r.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(5)));
		harness.Stub.Enqueue(HttpStatusCode.OK);

		using var response = await harness.SendAsync(HttpMethod.Post);

		harness.Delays.Should().Equal(TimeSpan.FromSeconds(5));
	}

	[Fact]
	public async Task RetryAfterSeconds_InTheBody_LongerThanTheMaximum_ReturnsTheResponseAtOnce_WithItsBodyIntact()
	{
		using var harness = new Harness();
		harness.Stub.Enqueue(HttpStatusCode.TooManyRequests, """{"detail":"Paused.","code":"start_limit","retry_after_seconds":31}""");

		using var response = await harness.SendAsync(HttpMethod.Post);

		response.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
		harness.Stub.Calls.Should().ContainSingle();
		harness.Delays.Should().BeEmpty();
		(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).Should().Contain("start_limit");
	}

	[Fact]
	public async Task NoRetryAfterAnywhere_BacksOff()
	{
		using var harness = new Harness();
		harness.Stub.Enqueue(HttpStatusCode.ServiceUnavailable, """{"detail":"maintenance","code":"maintenance"}""");
		harness.Stub.Enqueue(HttpStatusCode.OK);

		using var response = await harness.SendAsync(HttpMethod.Get);

		harness.Delays.Should().Equal(TimeSpan.FromSeconds(1));
	}

	[Fact]
	public async Task StreamedErrorBody_IsReadOnceForTheDelay_AndStillAvailableToTheErrorMapper()
	{
		var responses = new Queue<HttpResponseMessage>(
		[
			StreamedResponse(HttpStatusCode.TooManyRequests, """{"detail":"Slow down.","code":"start_limit","retry_after_seconds":90}""")
		]);
		var transport = new DelegateHandler((_, _) => Task.FromResult(responses.Dequeue()));
		using var client = TestClient.Create(transport, o => (o.MaxRetries, o.MaxRetryDelay) = (3, TimeSpan.FromSeconds(30)));

		var act = () => client.For<IProbe>().GetAsync("usage", TestContext.Current.CancellationToken);

		var thrown = await act.Should().ThrowAsync<NuanceLabsApiException>();
		thrown.Which.Message.Should().Be("Slow down.");
		thrown.Which.Code.Should().Be(NuanceLabsErrorCodes.StartLimit);
		thrown.Which.RetryAfter.Should().Be(TimeSpan.FromSeconds(90));
		transport.Requests.Should().ContainSingle();
	}

	[Fact]
	public async Task StreamedErrorBody_ThatIsRetried_DoesNotBreakTheNextAttempt()
	{
		var responses = new Queue<HttpResponseMessage>(
		[
			StreamedResponse(HttpStatusCode.ServiceUnavailable, """{"code":"busy","retry_after_seconds":0}"""),
			new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"active_sessions":2}""") }
		]);
		var transport = new DelegateHandler((_, _) => Task.FromResult(responses.Dequeue()));
		using var client = TestClient.Create(transport, o => (o.MaxRetries, o.RetryBaseDelay) = (1, TimeSpan.Zero));

		var usage = await client.Usage.GetAsync(TestContext.Current.CancellationToken);

		usage.ActiveSessions.Should().Be(2);
		transport.Requests.Should().HaveCount(2);
	}
}
