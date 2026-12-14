using System.Net;
using System.Net.Http.Headers;
using System.Text;
using NuanceLabs.Api.Test.Support;

namespace NuanceLabs.Api.Test.Core;

public class ErrorMapperTests
{
	private static async Task<NuanceLabsApiException> MapAsync(HttpStatusCode status, HttpContent content, string? reason = null, Action<HttpResponseMessage>? configure = null)
	{
		using var response = new HttpResponseMessage(status) { Content = content, ReasonPhrase = reason };
		configure?.Invoke(response);
		var exception = await NuanceLabsErrorMapper.CreateAsync(response);
		return exception.Should().BeOfType<NuanceLabsApiException>().Subject;
	}

	private static Task<NuanceLabsApiException> MapAsync(string body, HttpStatusCode status = HttpStatusCode.BadRequest, Action<HttpResponseMessage>? configure = null)
		=> MapAsync(status, new StringContent(body), configure: configure);

	[Fact]
	public async Task Success_IsNotAnError()
	{
		using var response = new HttpResponseMessage(HttpStatusCode.NoContent);

		(await NuanceLabsErrorMapper.CreateAsync(response)).Should().BeNull();
	}

	[Fact]
	public async Task StandardError_CarriesDetailCodeAndRetryAfter()
	{
		var exception = await MapAsync("""{"detail":"Too many conversations are starting at once.","code":"busy","retry_after_seconds":3}""", HttpStatusCode.ServiceUnavailable);

		exception.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
		exception.Message.Should().Be("Too many conversations are starting at once.");
		exception.Detail.Should().Be("Too many conversations are starting at once.");
		exception.Code.Should().Be(NuanceLabsErrorCodes.Busy);
		exception.RetryAfter.Should().Be(TimeSpan.FromSeconds(3));
		exception.RequestId.Should().BeNull();
		exception.ErrorType.Should().BeNull();
		exception.SafetyError.Should().BeNull();
		exception.Active.Should().BeNull();
		exception.Limit.Should().BeNull();
		exception.RenewsAt.Should().BeNull();
		exception.MaxCharacters.Should().BeNull();
		exception.Body.Should().NotBeNull();
	}

	[Fact]
	public async Task SafetyRefusal_ExposesTheTypedErrorObject_AndTheBodyRequestId()
	{
		var exception = await MapAsync("""
			{
			  "detail": "New conversations are paused after repeated violations.",
			  "code": "policy_curfew",
			  "retry_after_seconds": 7200,
			  "type": "error",
			  "error": { "type": "policy_error", "code": "policy_curfew", "message": "Paused for a while.", "retry_after_seconds": 7100 },
			  "request_id": "req_01JC3M5Z8Q4T6V2X9B7N1K0F3D"
			}
			""", HttpStatusCode.Forbidden, r => r.Headers.Add("request-id", "req_from_header"));

		exception.Code.Should().Be(NuanceLabsErrorCodes.PolicyCurfew);
		exception.ErrorType.Should().Be("error");
		exception.SafetyError!.Type.Should().Be("policy_error");
		exception.SafetyError.Code.Should().Be("policy_curfew");
		exception.SafetyError.Message.Should().Be("Paused for a while.");
		exception.SafetyError.RetryAfterSeconds.Should().Be(7100);
		exception.RequestId.Should().Be("req_01JC3M5Z8Q4T6V2X9B7N1K0F3D", "the body's request_id wins over the header");
		exception.RetryAfter.Should().Be(TimeSpan.FromSeconds(7200));
	}

	[Fact]
	public async Task SafetyRefusalWithoutATopLevelCode_UsesTheErrorCode_AndItsMessage()
	{
		var exception = await MapAsync("""{"type":"error","error":{"type":"policy_error","code":"app_review_refused","message":"Your prompt was refused.","retry_after_seconds":60}}""");

		exception.Code.Should().Be(NuanceLabsErrorCodes.AppReviewRefused);
		exception.Message.Should().Be("Your prompt was refused.");
		exception.Detail.Should().BeNull();
		exception.RetryAfter.Should().Be(TimeSpan.FromSeconds(60));
	}

	[Fact]
	public async Task RequestId_FallsBackToTheHeader()
	{
		var exception = await MapAsync("""{"detail":"x"}""", configure: r => r.Headers.Add("request-id", "req_header"));

		exception.RequestId.Should().Be("req_header");
	}

	[Fact]
	public async Task ConcurrencyLimit_CarriesActiveAndLimit()
	{
		var exception = await MapAsync("""{"detail":"Too many.","code":"concurrency_limit","active":3,"limit":3}""", HttpStatusCode.Conflict);

		exception.Code.Should().Be(NuanceLabsErrorCodes.ConcurrencyLimit);
		exception.Active.Should().Be(3);
		exception.Limit.Should().Be(3);
	}

	[Fact]
	public async Task CreditsSpent_CarriesRenewsAt()
	{
		var exception = await MapAsync("""{"detail":"Spent.","code":"credits_spent","renews_at":"2026-12-15T00:00:00Z"}""", HttpStatusCode.TooManyRequests);

		exception.Code.Should().Be(NuanceLabsErrorCodes.CreditsSpent);
		exception.RenewsAt.Should().Be(new DateTimeOffset(2026, 12, 15, 0, 0, 0, TimeSpan.Zero));
	}

	[Fact]
	public async Task PromptTooLong_CarriesMaxCharacters_AndLegalBlockedItsReason()
	{
		var tooLong = await MapAsync("""{"detail":"Too long.","code":"prompt_too_long","max_characters":12000}""");
		var blocked = await MapAsync("""{"detail":"No.","code":"legal_blocked","reason":"region"}""", HttpStatusCode.Forbidden);

		tooLong.MaxCharacters.Should().Be(12000);
		blocked.Body!.Reason.Should().Be("region");
	}

	[Fact]
	public async Task UnrecognisedFields_AreKeptOnTheBody()
	{
		var exception = await MapAsync("""{"detail":"x","something_new":[1]}""");

		exception.Body!.AdditionalProperties.Keys.Should().Equal("something_new");
	}

	[Fact]
	public async Task A422WithAStructuredDetail_UsesItsRawText()
	{
		var exception = await MapAsync("""{"detail":[{"loc":["body","end_user_id"],"msg":"bad"}]}""", HttpStatusCode.UnprocessableEntity);

		exception.Message.Should().Be("""[{"loc":["body","end_user_id"],"msg":"bad"}]""");
	}

	[Theory]
	[InlineData("Bad Gateway from proxy", "Bad Gateway from proxy")]
	[InlineData("  \"quoted\"  ", "\"quoted\"")]
	public async Task PlainTextBodies_AreTheMessage(string body, string expected)
	{
		var exception = await MapAsync(body, HttpStatusCode.BadGateway);

		exception.Message.Should().Be(expected);
		exception.Body.Should().BeNull();
		exception.Code.Should().BeNull();
	}

	[Fact]
	public async Task LongText_IsTruncated()
	{
		var exception = await MapAsync(new string('x', 600));

		exception.Message.Should().Be(new string('x', NuanceLabsErrorMapper.MaxTextLength) + "...");
	}

	[Theory]
	[InlineData("")]
	[InlineData("   ")]
	[InlineData("[1,2]")]
	[InlineData("{not json")]
	[InlineData("{}")]
	[InlineData("null")]
	[InlineData("""{"detail":"  ","error":{"message":""}}""")]
	[InlineData("""{"objects":[]}""")]
	[InlineData("<html><body>Bad gateway</body></html>")]
	public async Task NoReadableMessage_FallsBackToTheStatus(string body)
		=> (await MapAsync(body, HttpStatusCode.BadGateway)).Message.Should().Be("HTTP 502 (Bad Gateway)");

	[Theory]
	[InlineData(null, "HTTP 599 (599)")]
	[InlineData("Custom", "HTTP 599 (Custom)")]
	public async Task Fallback_NamesTheReasonPhraseOrStatus(string? reason, string expected)
		=> (await MapAsync((HttpStatusCode)599, new StringContent(""), reason)).Message.Should().Be(expected);

	[Fact]
	public async Task RetryAfter_FromTheHeader_IsCarried_AndWinsOverTheBody()
	{
		var exception = await MapAsync(
			"""{"detail":"x","retry_after_seconds":3}""",
			HttpStatusCode.TooManyRequests,
			r => r.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(60)));

		exception.RetryAfter.Should().Be(TimeSpan.FromSeconds(60));
	}

	[Fact]
	public async Task RetryAfter_AsAPastDate_IsZero()
	{
		var exception = await MapAsync("", HttpStatusCode.TooManyRequests, r => r.Headers.RetryAfter = new RetryConditionHeaderValue(DateTimeOffset.UtcNow.AddMinutes(-1)));

		exception.RetryAfter.Should().Be(TimeSpan.Zero);
	}

	[Fact]
	public async Task RetryAfter_AsAFutureDate_IsTheWait()
	{
		var exception = await MapAsync("", HttpStatusCode.TooManyRequests, r => r.Headers.RetryAfter = new RetryConditionHeaderValue(DateTimeOffset.UtcNow.AddMinutes(10)));

		exception.RetryAfter.Should().BeCloseTo(TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(1));
	}

	[Theory]
	[InlineData("""{"retry_after_seconds":-5}""", 0)]
	[InlineData("""{"retry_after_seconds":99999999999}""", NuanceLabsErrorMapper.MaxRetryAfterSeconds)]
	[InlineData("""{"retry_after_seconds":"7"}""", 7)]
	public async Task RetryAfterSeconds_IsClampedAndReadTolerantly(string body, long expectedSeconds)
		=> (await MapAsync(body, HttpStatusCode.TooManyRequests)).RetryAfter.Should().Be(TimeSpan.FromSeconds(expectedSeconds));

	[Fact]
	public async Task NoRetryAfterAnywhere_IsNull()
		=> (await MapAsync("""{"detail":"x"}""", HttpStatusCode.TooManyRequests)).RetryAfter.Should().BeNull();

	[Fact]
	public async Task RetryAfterAsync_ReadsTheHeaderThenTheBody_AndLeavesTheBodyReadable()
	{
		using var withHeader = new HttpResponseMessage(HttpStatusCode.TooManyRequests) { Content = new StringContent("""{"retry_after_seconds":9}""") };
		withHeader.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(2));
		using var withBody = new HttpResponseMessage(HttpStatusCode.TooManyRequests) { Content = new StringContent("""{"retry_after_seconds":9}""") };
		using var withNeither = new HttpResponseMessage(HttpStatusCode.TooManyRequests) { Content = new StringContent("busy") };

		(await NuanceLabsErrorMapper.RetryAfterAsync(withHeader)).Should().Be(TimeSpan.FromSeconds(2));
		(await NuanceLabsErrorMapper.RetryAfterAsync(withBody)).Should().Be(TimeSpan.FromSeconds(9));
		(await NuanceLabsErrorMapper.RetryAfterAsync(withNeither)).Should().BeNull();
		(await withBody.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).Should().Be("""{"retry_after_seconds":9}""");
	}

	[Fact]
	public async Task UnsupportedCharset_FallsBackToTheStatus()
	{
		var content = new ByteArrayContent(Encoding.UTF8.GetBytes("""{"detail":"x"}"""));
		content.Headers.TryAddWithoutValidation("Content-Type", "application/json; charset=no-such-charset");

		(await MapAsync(HttpStatusCode.InternalServerError, content)).Message.Should().Be("HTTP 500 (Internal Server Error)");
	}

	private sealed class FailingContent(Exception failure) : HttpContent
	{
		protected override Task SerializeToStreamAsync(Stream stream, System.Net.TransportContext? context)
		{
			ArgumentNullException.ThrowIfNull(stream);
			_ = context;
			throw failure;
		}

		protected override bool TryComputeLength(out long length)
		{
			length = 0;
			return false;
		}
	}

	public static TheoryData<Exception> ReadFailures => new()
	{
		new HttpRequestException("reset"),
		new IOException("broken pipe")
	};

	[Theory]
	[MemberData(nameof(ReadFailures))]
	public async Task BodyLostWhileReading_FallsBackToTheStatus(Exception failure)
		=> (await MapAsync(HttpStatusCode.ServiceUnavailable, new FailingContent(failure))).Message.Should().Be("HTTP 503 (Service Unavailable)");

	[Fact]
	public async Task OtherReadFailures_Propagate()
	{
		using var response = new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = new FailingContent(new NotSupportedException("bug")) };

		var act = () => NuanceLabsErrorMapper.CreateAsync(response);

		await act.Should().ThrowAsync<NotSupportedException>();
	}

	[Fact]
	public Task Client_RaisesTheMappedException()
		=> TestClient.ShouldFailAsync(
			(client, ct) => client.Usage.GetAsync(ct),
			HttpStatusCode.NotFound,
			"""{"detail":"Not found."}""",
			"Not found.");
}
