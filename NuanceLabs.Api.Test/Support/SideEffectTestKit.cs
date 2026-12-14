namespace NuanceLabs.Api.Test.Support;

/// <summary>
/// Assertions for the read-only mode, shared by every group (imported with <c>using static</c> by the test project): a
/// read-only client must refuse each operation that changes Nuance Labs or spends credits before anything is sent, and
/// still send reads.
/// </summary>
internal static class SideEffectTestKit
{
	/// <summary>
	/// Asserts that a read-only server client refuses <paramref name="call"/> with <paramref name="method"/> on
	/// <paramref name="path"/> (relative to <see cref="TestClient.BaseUrl"/>) and sends nothing.
	/// </summary>
	public static async Task ShouldBeRefusedWhenReadOnlyAsync(Func<NuanceLabsClient, CancellationToken, Task> call, string method, string path)
	{
		var stub = new StubHandler();
		using var client = TestClient.Create(stub, o => o.IsReadOnly = true);

		await AssertRefusedAsync(() => call(client, TestContext.Current.CancellationToken), method, path, stub);
	}

	/// <summary>As <see cref="ShouldBeRefusedWhenReadOnlyAsync"/>, for a session client.</summary>
	public static async Task ShouldBeRefusedWhenReadOnlySessionAsync(Func<NuanceLabsSessionClient, CancellationToken, Task> call, string method, string path)
	{
		var stub = new StubHandler();
		using var client = TestClient.CreateSession(stub, o => o.IsReadOnly = true);

		await AssertRefusedAsync(() => call(client, TestContext.Current.CancellationToken), method, path, stub);
	}

	private static async Task AssertRefusedAsync(Func<Task> act, string method, string path, StubHandler stub)
	{
		var thrown = await act.Should().ThrowAsync<NuanceLabsReadOnlyException>();
		thrown.Which.Method.Should().Be(method);
		thrown.Which.Path.Should().Be(TestClient.BaseUrl + path.TrimStart('/'));
		stub.Calls.Should().BeEmpty();
	}

	/// <summary>Asserts that a read-only server client sends <paramref name="call"/>, a read-only operation, exactly once, and returns what it read.</summary>
	public static async Task<T> ReadWhenReadOnlyAsync<T>(Func<NuanceLabsClient, CancellationToken, Task<T>> call, string response)
	{
		var stub = TestClient.Stub(response);
		using var client = TestClient.Create(stub, o => o.IsReadOnly = true);
		var result = await call(client, TestContext.Current.CancellationToken);
		stub.Calls.Should().ContainSingle();
		return result;
	}

	/// <summary>As <see cref="ReadWhenReadOnlyAsync{T}"/>, for a session client.</summary>
	public static async Task<T> ReadWhenReadOnlySessionAsync<T>(Func<NuanceLabsSessionClient, CancellationToken, Task<T>> call, string response)
	{
		var stub = TestClient.Stub(response);
		using var client = TestClient.CreateSession(stub, o => o.IsReadOnly = true);
		var result = await call(client, TestContext.Current.CancellationToken);
		stub.Calls.Should().ContainSingle();
		return result;
	}
}
