using System.Net;

namespace NuanceLabs.Api.Test.Support;

internal static class TestClient
{
	public const string BaseUrl = "https://api.nuancelabs.test/";

	/// <summary>The server API key every request of a <see cref="Create(StubHandler, Action{NuanceLabsServerClientOptions}?)"/> client carries.</summary>
	public const string ApiKey = "nk_TEST-not-a-real-key";

	/// <summary>The session token every request of a <see cref="CreateSession(StubHandler, Action{NuanceLabsSessionClientOptions}?)"/> client carries.</summary>
	public const string SessionToken = "st_TEST-not-a-real-token";

	/// <summary>The <c>Authorization</c> header of a server client.</summary>
	public const string Bearer = "Bearer " + ApiKey;

	/// <summary>The <c>Authorization</c> header of a session client.</summary>
	public const string SessionBearer = "Bearer " + SessionToken;

	/// <summary>A server client for <see cref="BaseUrl"/> with a fake API key and no retries.</summary>
	public static NuanceLabsClient Create(StubHandler stub, Action<NuanceLabsServerClientOptions>? tweak = null)
		=> Create((HttpMessageHandler)stub, tweak);

	/// <summary>As <see cref="Create(StubHandler, Action{NuanceLabsServerClientOptions}?)"/>, over any transport.</summary>
	public static NuanceLabsClient Create(HttpMessageHandler transport, Action<NuanceLabsServerClientOptions>? tweak = null)
	{
		var options = new NuanceLabsServerClientOptions { BaseUrl = BaseUrl, ApiKey = ApiKey, MaxRetries = 0 };
		tweak?.Invoke(options);
		return new NuanceLabsClient(options, transport);
	}

	/// <summary>A session client for <see cref="BaseUrl"/> with a fake session token and no retries.</summary>
	public static NuanceLabsSessionClient CreateSession(StubHandler stub, Action<NuanceLabsSessionClientOptions>? tweak = null)
	{
		var options = new NuanceLabsSessionClientOptions { BaseUrl = BaseUrl, SessionToken = SessionToken, MaxRetries = 0 };
		tweak?.Invoke(options);
		return new NuanceLabsSessionClient(options, stub);
	}

	/// <summary>A stub that answers one request with <paramref name="json"/>.</summary>
	public static StubHandler Stub(string json, HttpStatusCode status = HttpStatusCode.OK)
	{
		var stub = new StubHandler();
		stub.Enqueue(status, json);
		return stub;
	}

	/// <summary>Sends <paramref name="call"/> through a server client whose transport answers <paramref name="response"/>, and returns the one request it made.</summary>
	public static async Task<RecordedCall> CaptureAsync(Func<NuanceLabsClient, CancellationToken, Task> call, string response = "{}")
	{
		var stub = Stub(response);
		using var client = Create(stub);
		await call(client, TestContext.Current.CancellationToken);
		return stub.Calls.Should().ContainSingle().Subject;
	}

	/// <summary>As <see cref="CaptureAsync"/>, through a session client.</summary>
	public static async Task<RecordedCall> CaptureSessionAsync(Func<NuanceLabsSessionClient, CancellationToken, Task> call, string response = "{}")
	{
		var stub = Stub(response);
		using var client = CreateSession(stub);
		await call(client, TestContext.Current.CancellationToken);
		return stub.Calls.Should().ContainSingle().Subject;
	}

	/// <summary>Sends <paramref name="call"/> through a server client whose transport answers <paramref name="response"/>, and returns what it read.</summary>
	public static async Task<T> ReadAsync<T>(Func<NuanceLabsClient, CancellationToken, Task<T>> call, string response)
	{
		using var client = Create(Stub(response));
		return await call(client, TestContext.Current.CancellationToken);
	}

	/// <summary>As <see cref="ReadAsync{T}"/>, through a session client.</summary>
	public static async Task<T> ReadSessionAsync<T>(Func<NuanceLabsSessionClient, CancellationToken, Task<T>> call, string response)
	{
		using var client = CreateSession(Stub(response));
		return await call(client, TestContext.Current.CancellationToken);
	}

	/// <summary>Asserts that <paramref name="act"/> raises <see cref="NuanceLabsApiException"/> with the status and message.</summary>
	public static async Task<NuanceLabsApiException> ShouldFailWithAsync(Func<Task> act, HttpStatusCode status, string message)
	{
		var thrown = await act.Should().ThrowAsync<NuanceLabsApiException>();
		thrown.Which.StatusCode.Should().Be(status);
		thrown.Which.Message.Should().Be(message);
		return thrown.Which;
	}

	/// <summary>Asserts that <paramref name="call"/> raises <see cref="NuanceLabsApiException"/> when the server answers <paramref name="status"/> and <paramref name="response"/>.</summary>
	public static async Task<NuanceLabsApiException> ShouldFailAsync(Func<NuanceLabsClient, CancellationToken, Task> call, HttpStatusCode status, string response, string message)
	{
		using var client = Create(Stub(response, status));
		return await ShouldFailWithAsync(() => call(client, TestContext.Current.CancellationToken), status, message);
	}
}
