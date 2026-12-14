using System.Net;
using System.Text.Json;
using NuanceLabs.Api.Models.SessionTokens;
using NuanceLabs.Api.Test.Support;

namespace NuanceLabs.Api.Test.Groups;

public class SessionTokensTests
{
	private const string Response = """{"token":"st_abc","expires_at":"2026-12-14T10:00:00Z","warnings":["w1","w2"],"extra":1}""";

	private static CreateSessionTokenRequest Minimal => new()
	{
		Personality = new PersonalityChoice { SystemPrompt = "You are a test persona." },
		EndUserId = "user-1"
	};

	[Fact]
	public async Task CreateAsync_PostsTheRequestAsSnakeCaseJson()
	{
		var call = await TestClient.CaptureAsync((c, ct) => c.SessionTokens.CreateAsync(Minimal, ct), Response);

		call.ShouldBe(
			HttpMethod.Post,
			"/session-tokens",
			body: """{"personality":{"system_prompt":"You are a test persona."},"end_user_id":"user-1"}""");
	}

	[Fact]
	public async Task CreateAsync_ReadsTheTokenResponse()
	{
		var result = await TestClient.ReadAsync((c, ct) => c.SessionTokens.CreateAsync(Minimal, ct), Response);

		result.Token.Should().Be("st_abc");
		result.ExpiresAt.Should().Be(DateTimeOffset.Parse("2026-12-14T10:00:00Z", System.Globalization.CultureInfo.InvariantCulture));
		result.Warnings.Should().Equal("w1", "w2");
		result.AdditionalProperties.Should().ContainKey("extra");
	}

	[Fact]
	public async Task CreateAsync_Returns201AsSuccess()
	{
		var stub = TestClient.Stub(Response, HttpStatusCode.Created);
		using var client = TestClient.Create(stub);

		var result = await client.SessionTokens.CreateAsync(Minimal, TestContext.Current.CancellationToken);

		result.Token.Should().Be("st_abc");
	}

	[Fact]
	public async Task CreateAsync_SendsEveryOptionalField()
	{
		var request = new CreateSessionTokenRequest
		{
			Personality = new PersonalityChoice { PersonaId = "sonia", SystemPrompt = "p" },
			EndUserId = "a:b.c_d-e",
			Interface = "web",
			Expressiveness = 1.5,
			InterfaceSetup = new InterfaceSetup
			{
				Delegation = new DelegationSetup
				{
					Type = DelegationType.Responses,
					Responses = new ResponsesSetup
					{
						Model = "m",
						Instructions = "i",
						Tools =
						[
							new ToolDefinition
							{
								Name = "lookup",
								Description = "d",
								Parameters = JsonElement.Parse("""{"type":"object"}"""),
								Policy = new ToolPolicy { Confirm = true, SafetyResource = false },
								Annotations = new ToolAnnotations { DestructiveHint = false, ReadOnlyHint = true, IdempotentHint = true }
							}
						]
					}
				},
				Video = new VideoSetup { Input = new VideoInputSetup { Camera = true } },
				RuntimeTools = new RuntimeTools { StayQuiet = true, EndCall = false, CallTime = true }
			}
		};

		var call = await TestClient.CaptureAsync((c, ct) => c.SessionTokens.CreateAsync(request, ct), Response);

		call.Body.Should().Be(
			"""{"personality":{"system_prompt":"p","persona_id":"sonia"},"end_user_id":"a:b.c_d-e","interface":"web","interface_setup":{"delegation":{"type":"responses","responses":{"model":"m","instructions":"i","tools":[{"type":"function","name":"lookup","description":"d","parameters":{"type":"object"},"policy":{"confirm":true,"safety_resource":false},"annotations":{"destructiveHint":false,"readOnlyHint":true,"idempotentHint":true}}]}},"video":{"input":{"camera":true}},"runtime_tools":{"stay_quiet":true,"end_call":false,"call_time":true}},"expressiveness":1.5}""");
	}

	[Theory]
	[InlineData(DelegationType.Client, "client")]
	[InlineData(DelegationType.Responses, "responses")]
	[InlineData(DelegationType.None, "none")]
	public void DelegationType_UsesTheWireNames(DelegationType type, string wire)
		=> JsonSerializer.Serialize(type, NuanceLabsJson.Options).Should().Be($"\"{wire}\"");

	[Fact]
	public Task CreateAsync_IsRefusedWhenReadOnly()
		=> ShouldBeRefusedWhenReadOnlyAsync((c, ct) => c.SessionTokens.CreateAsync(Minimal, ct), "POST", "session-tokens");

	[Fact]
	public async Task CreateAsync_MapsErrors()
	{
		var thrown = await TestClient.ShouldFailAsync(
			(c, ct) => c.SessionTokens.CreateAsync(Minimal, ct),
			HttpStatusCode.Unauthorized,
			"""{"detail":"Invalid API key","code":"invalid_api_key"}""",
			"Invalid API key");

		thrown.Code.Should().Be("invalid_api_key");
	}

	[Theory]
	[InlineData("")]
	[InlineData("has space")]
	[InlineData("bad/slash")]
	public void EndUserId_RefusesCharactersOutsideTheDocumentedSet(string value)
		=> ((Action)(() => _ = new CreateSessionTokenRequest { EndUserId = value })).Should().Throw<ArgumentException>().Which.ParamName.Should().Be("EndUserId");

	[Fact]
	public void EndUserId_RefusesATrailingNewline_AndMoreThan128Characters()
	{
		((Action)(() => _ = new CreateSessionTokenRequest { EndUserId = "ok\n" })).Should().Throw<ArgumentException>();
		((Action)(() => _ = new CreateSessionTokenRequest { EndUserId = new string('a', 129) })).Should().Throw<ArgumentException>();
		new CreateSessionTokenRequest { EndUserId = new string('a', 128) }.EndUserId.Should().HaveLength(128);
		new CreateSessionTokenRequest { EndUserId = null }.EndUserId.Should().BeNull();
	}

	[Theory]
	[InlineData("Sam")]
	[InlineData("-sam")]
	[InlineData("")]
	[InlineData("sam\n")]
	public void PersonaId_RefusesWhatIsNotALowerCaseSlug(string value)
		=> ((Action)(() => _ = new PersonalityChoice { PersonaId = value })).Should().Throw<ArgumentException>().Which.ParamName.Should().Be("PersonaId");

	[Fact]
	public void PersonaId_AcceptsKnownAndMaximumLengthSlugs()
	{
		new PersonalityChoice { PersonaId = PersonaIds.Sonia }.PersonaId.Should().Be("sonia");
		new PersonalityChoice { PersonaId = "a" + new string('b', 63) }.PersonaId.Should().HaveLength(64);
		((Action)(() => _ = new PersonalityChoice { PersonaId = "a" + new string('b', 64) })).Should().Throw<ArgumentException>();
	}

	[Fact]
	public void SystemPrompt_MustBeOneToSixtyFourThousandCharacters()
	{
		((Action)(() => _ = new PersonalityChoice { SystemPrompt = string.Empty })).Should().Throw<ArgumentException>().Which.ParamName.Should().Be("SystemPrompt");
		((Action)(() => _ = new PersonalityChoice { SystemPrompt = new string('x', 64001) })).Should().Throw<ArgumentException>();
		new PersonalityChoice { SystemPrompt = new string('x', 64000) }.SystemPrompt.Should().HaveLength(64000);
		new PersonalityChoice { SystemPrompt = "x" }.SystemPrompt.Should().Be("x");
	}

	[Theory]
	[InlineData(-0.1)]
	[InlineData(2.1)]
	[InlineData(double.NaN)]
	[InlineData(double.PositiveInfinity)]
	public void Expressiveness_RefusesValuesOutsideZeroToTwo(double value)
		=> ((Action)(() => _ = new CreateSessionTokenRequest { Expressiveness = value })).Should().Throw<ArgumentOutOfRangeException>().Which.ParamName.Should().Be("Expressiveness");

	[Theory]
	[InlineData(0.0)]
	[InlineData(2.0)]
	public void Expressiveness_AcceptsTheBounds(double value)
		=> new CreateSessionTokenRequest { Expressiveness = value }.Expressiveness.Should().Be(value);
}
