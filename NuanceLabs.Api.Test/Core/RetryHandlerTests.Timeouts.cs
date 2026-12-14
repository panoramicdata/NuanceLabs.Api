using Microsoft.Extensions.Logging;
using System.Net;
using NuanceLabs.Api.Handlers;
using NuanceLabs.Api.Models.Usage;
using NuanceLabs.Api.Test.Support;

namespace NuanceLabs.Api.Test.Core;

public partial class RetryHandlerTests
{
	/// <summary>A transport that never answers: it waits until its cancellation token fires.</summary>
	private static DelegateHandler Hanging()
		=> new(async (_, token) =>
		{
			await Task.Delay(Timeout.InfiniteTimeSpan, token);
			throw new InvalidOperationException("unreachable");
		});

	/// <summary>Gets the usage through a client that retries once with no back-off.</summary>
	private static async Task<UsageReport> GetUsageWithOneImmediateRetryAsync(HttpMessageHandler transport)
	{
		using var client = TestClient.Create(transport, o => (o.MaxRetries, o.RetryBaseDelay) = (1, TimeSpan.Zero));
		return await client.Usage.GetAsync(TestContext.Current.CancellationToken);
	}

	[Fact]
	public async Task AttemptTimeout_RaisesTimeoutException()
	{
		using var harness = new Harness(o => o.Timeout = TimeSpan.FromMilliseconds(1), Hanging());

		var act = () => harness.SendAsync(HttpMethod.Get);

		var thrown = await act.Should().ThrowAsync<TimeoutException>();
		thrown.Which.Message.Should().Be("NuanceLabs did not respond within 00:00:00.0010000.");
		thrown.Which.InnerException.Should().BeAssignableTo<OperationCanceledException>();
	}

	[Fact]
	public async Task CallerCancellation_RaisesOperationCanceled()
	{
		using var cts = new CancellationTokenSource();
		using var invoker = new HttpMessageInvoker(new RetryHandler(new NuanceLabsServerClientOptions()) { InnerHandler = Hanging() });

		var sending = invoker.SendAsync(new HttpRequestMessage(HttpMethod.Get, Url), cts.Token);
		await cts.CancelAsync();
		var act = () => sending;

		await act.Should().ThrowAsync<OperationCanceledException>();
	}

	[Fact]
	public async Task CallerCancellation_DuringBackOff_RaisesOperationCanceled()
	{
		using var cts = new CancellationTokenSource();
		var stub = new StubHandler();
		stub.Enqueue(HttpStatusCode.ServiceUnavailable);
		var handler = new RetryHandler(new NuanceLabsServerClientOptions { MaxRetries = 1 })
		{
			InnerHandler = stub,
			Delay = (_, token) =>
			{
				cts.Cancel();
				return Task.Delay(Timeout.InfiniteTimeSpan, token);
			}
		};
		using var invoker = new HttpMessageInvoker(handler);

		var act = () => invoker.SendAsync(new HttpRequestMessage(HttpMethod.Get, Url), cts.Token);

		await act.Should().ThrowAsync<OperationCanceledException>();
		stub.Calls.Should().ContainSingle();
	}

	[Fact]
	public async Task Client_DefaultDelay_RetriesWithoutWaitingForAZeroBackOff()
	{
		var stub = new StubHandler();
		stub.Enqueue(HttpStatusCode.ServiceUnavailable);
		stub.Enqueue(HttpStatusCode.OK, """{"active_sessions":5}""");
		var usage = await GetUsageWithOneImmediateRetryAsync(stub);

		usage.ActiveSessions.Should().Be(5);
		stub.Calls.Should().HaveCount(2);
	}

	[Fact]
	public async Task Logging_NamesMethodPathAndAttempt_ButNeverTheQuery()
	{
		using var harness = new Harness().Respond(HttpStatusCode.ServiceUnavailable, HttpStatusCode.OK);

		using var response = await harness.SendAsync(HttpMethod.Get);

		harness.Logger.Entries.Should().Equal(
			(LogLevel.Debug, "NuanceLabs GET https://nuancelabs.test/usage (attempt 1)"),
			(LogLevel.Warning, "NuanceLabs returned 503 for GET https://nuancelabs.test/usage; retrying in 00:00:01"),
			(LogLevel.Debug, "NuanceLabs GET https://nuancelabs.test/usage (attempt 2)"));
		harness.Logger.Messages.Should().NotContain(m => m.Contains("secret") || m.Contains('?'));
	}

	[Fact]
	public async Task WithoutALogger_StillRetries()
	{
		using var harness = new Harness(o => o.Logger = null).Respond(HttpStatusCode.ServiceUnavailable, HttpStatusCode.OK);

		using var response = await harness.SendAsync(HttpMethod.Get);

		response.StatusCode.Should().Be(HttpStatusCode.OK);
		harness.Logger.Entries.Should().BeEmpty();
	}

	[Fact]
	public async Task Client_Timeout_RaisesTimeoutException()
	{
		using var client = TestClient.Create(Hanging(), o => o.Timeout = TimeSpan.FromMilliseconds(1));

		var act = () => client.Usage.GetAsync(TestContext.Current.CancellationToken);

		await act.Should().ThrowAsync<TimeoutException>();
	}

	[Fact]
	public async Task Client_CallerCancellation_RaisesOperationCanceled()
	{
		using var cts = new CancellationTokenSource();
		using var client = TestClient.Create(Hanging());

		var sending = client.Usage.GetAsync(cts.Token);
		await cts.CancelAsync();
		var act = () => sending;

		await act.Should().ThrowAsync<OperationCanceledException>();
	}
}
