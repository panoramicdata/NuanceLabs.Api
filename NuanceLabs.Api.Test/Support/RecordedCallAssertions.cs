namespace NuanceLabs.Api.Test.Support;

/// <summary>Assertions on a request recorded by <see cref="StubHandler"/>, shared by every endpoint group's tests.</summary>
internal static class RecordedCallAssertions
{
	/// <summary>The query string of a request that sends no parameters.</summary>
	public const string NoQuery = "";

	/// <summary>Asserts the method, escaped path, query and body of a recorded request. A <see langword="null"/> body means none was sent, or an empty one.</summary>
	public static void ShouldMatch(this RecordedCall call, HttpMethod method, string path, string query, string? body)
	{
		call.Method.Should().Be(method);
		call.Uri.AbsolutePath.Should().Be(path);
		call.Uri.Query.Should().Be(query);
		if (body is null)
		{
			call.Body.Should().BeNullOrEmpty();
		}
		else
		{
			call.Body.Should().Be(body);
		}
	}

	/// <summary>
	/// Asserts the method, escaped path, query (with its leading <c>?</c>, or empty) and body of a recorded request, and that
	/// it carried <paramref name="authorization"/>, <c>Accept: application/json</c> and a <c>User-Agent</c>. A body must be
	/// sent as <c>application/json</c>; a POST without one must be sent with <c>Content-Length: 0</c>.
	/// </summary>
	public static void ShouldBe(this RecordedCall call, HttpMethod method, string path, string query = NoQuery, string? body = null, string authorization = TestClient.Bearer)
	{
		call.ShouldMatch(method, path, query, body);
		call.Auth.Should().Be(authorization);
		call.Accept.Should().Be("application/json");
		call.UserAgent.Should().StartWith("NuanceLabs.Api/");
		if (body is not null)
		{
			call.ContentType.Should().Be("application/json");
			call.ContentLength.Should().Be(System.Text.Encoding.UTF8.GetByteCount(body));
		}
		else if (method == HttpMethod.Post)
		{
			call.ContentLength.Should().Be(0, "the API answers 411 to a POST without Content-Length");
		}
	}
}
