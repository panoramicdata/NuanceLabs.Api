namespace NuanceLabs.Api.Test.Core;

public class OptionsTests
{
	private const string Thumbprint = "AB:CD:EF:01:23:45:67:89:ab:cd:ef:01:23:45:67:89:AB:CD:EF:01:23:45:67:89:AB:CD:EF:01:23:45:67:89";

	private static NuanceLabsServerClientOptions Valid(Action<NuanceLabsServerClientOptions>? tweak = null)
	{
		var options = new NuanceLabsServerClientOptions { ApiKey = "nk_key" };
		tweak?.Invoke(options);
		return options;
	}

	public static TheoryData<string, Action<NuanceLabsServerClientOptions>> InvalidOptions => new()
	{
		{ "BaseUrl", o => o.BaseUrl = "" },
		{ "BaseUrl", o => o.BaseUrl = null! },
		{ "BaseUrl", o => o.BaseUrl = "nuancelabs.test/x" },
		{ "BaseUrl", o => o.BaseUrl = "/relative/path" },
		{ "BaseUrl", o => o.BaseUrl = "ftp://nuancelabs.test/" },
		{ "BaseUrl", o => o.BaseUrl = "https://user:secret@nuancelabs.test/" },
		{ "BaseUrl", o => o.BaseUrl = "https://nuancelabs.test/?apikey=x" },
		{ "BaseUrl", o => o.BaseUrl = "https://nuancelabs.test/#top" },
		{ "ApiKey", o => o.ApiKey = null },
		{ "ApiKey", o => o.ApiKey = " " },
		{ "ApiKey", o => o.ApiKey = "nk_key\r\nX-Injected: 1" },
		{ "ApiKey", o => o.ApiKey = "nk_key\0" },
		{ "UserAgent", o => o.UserAgent = "agent\n" },
		{ "thumbprint", o => o.TrustedServerCertificateThumbprint = "ABCD" },
		{ "MaxRetries", o => o.MaxRetries = -1 },
		{ "Timeout", o => o.Timeout = TimeSpan.Zero },
		{ "Timeout", o => o.Timeout = TimeSpan.MaxValue },
		{ "RetryBaseDelay", o => o.RetryBaseDelay = TimeSpan.FromTicks(-1) },
		{ "MaxRetryDelay", o => o.MaxRetryDelay = TimeSpan.Zero },
		{ "MaxRetryDelay", o => o.MaxRetryDelay = TimeSpan.FromDays(30) }
	};

	[Theory]
	[MemberData(nameof(InvalidOptions))]
	public void Validate_RejectsInvalidOptions(string parameter, Action<NuanceLabsServerClientOptions> tweak)
	{
		var options = Valid(tweak);

		var act = options.Validate;

		act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be(parameter);
	}

	public static TheoryData<Action<NuanceLabsServerClientOptions>> ValidOptions => new()
	{
		o => { },
		o => o.BaseUrl = "http://nuancelabs.test/prefix/",
		o => o.BaseUrl = "https://nuancelabs.test",
		o => o.ApiKey = "any-prefix-is-fine",
		o => o.UserAgent = " ",
		o => o.UserAgent = "MyApp/1.0",
		o => o.TrustedServerCertificateThumbprint = Thumbprint,
		o => o.TrustedServerCertificateThumbprint = " ",
		o => (o.MaxRetries, o.RetryBaseDelay) = (0, TimeSpan.Zero),
		o => (o.Timeout, o.MaxRetryDelay) = (TimeSpan.FromMilliseconds(int.MaxValue), TimeSpan.FromMilliseconds(int.MaxValue))
	};

	[Theory]
	[MemberData(nameof(ValidOptions))]
	public void Validate_AcceptsValidOptions(Action<NuanceLabsServerClientOptions> tweak)
	{
		var act = Valid(tweak).Validate;

		act.Should().NotThrow();
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("st_token\r\nX-Injected: 1")]
	public void SessionOptions_RequireACleanSessionToken(string? token)
	{
		var options = new NuanceLabsSessionClientOptions { SessionToken = token };

		var act = options.Validate;

		act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("SessionToken");
	}

	[Fact]
	public void SessionOptions_AcceptASessionToken()
	{
		var act = new NuanceLabsSessionClientOptions { SessionToken = "st_abc" }.Validate;

		act.Should().NotThrow();
	}

	[Fact]
	public void Defaults_AreDocumentedValues()
	{
		var options = new NuanceLabsServerClientOptions();

		options.BaseUrl.Should().Be("https://api.nuancelabs.ai/").And.Be(NuanceLabsClientOptions.DefaultBaseUrl);
		options.ApiKey.Should().BeNull();
		options.UserAgent.Should().BeNull();
		options.Timeout.Should().Be(TimeSpan.FromSeconds(100));
		options.MaxRetries.Should().Be(3);
		options.RetryBaseDelay.Should().Be(TimeSpan.FromSeconds(1));
		options.MaxRetryDelay.Should().Be(TimeSpan.FromSeconds(60));
		options.IsReadOnly.Should().BeFalse();
		options.Logger.Should().BeNull();
		options.TrustedServerCertificateThumbprint.Should().BeNull();
		options.ServerCertificateValidationCallback.Should().BeNull();
		new NuanceLabsSessionClientOptions().SessionToken.Should().BeNull();
	}

	[Fact]
	public void ToString_MasksTheApiKey()
		=> new NuanceLabsServerClientOptions { BaseUrl = "https://nuancelabs.test", ApiKey = "the-key", IsReadOnly = true }
			.ToString().Should().Be("NuanceLabsServerClientOptions { BaseUrl = https://nuancelabs.test, ApiKey = ***, IsReadOnly = True }");

	[Fact]
	public void ToString_MasksTheSessionToken()
		=> new NuanceLabsSessionClientOptions { BaseUrl = "https://nuancelabs.test", SessionToken = "st_secret" }
			.ToString().Should().Be("NuanceLabsSessionClientOptions { BaseUrl = https://nuancelabs.test, SessionToken = ***, IsReadOnly = False }");

	[Fact]
	public void ToString_ShowsAMissingKeyAsNone()
		=> new NuanceLabsServerClientOptions { BaseUrl = null! }.ToString()
			.Should().Be("NuanceLabsServerClientOptions { BaseUrl = , ApiKey = (none), IsReadOnly = False }");

	[Theory]
	[InlineData("https://user:secret@nuancelabs.test/x?y=1", "https://***@nuancelabs.test/x?y=1")]
	[InlineData("https://user:p@ss@nuancelabs.test", "https://***@nuancelabs.test")]
	[InlineData("https://nuancelabs.test/a@b", "https://nuancelabs.test/a@b")]
	[InlineData("https://nuancelabs.test", "https://nuancelabs.test")]
	[InlineData("not a url@all", "not a url@all")]
	public void ToString_MasksCredentialsInBaseUrl(string baseUrl, string shown)
	{
		var text = new NuanceLabsServerClientOptions { BaseUrl = baseUrl }.ToString();

		text.Should().StartWith($"NuanceLabsServerClientOptions {{ BaseUrl = {shown}, ");
		text.Should().NotContain("secret").And.NotContain("p@ss");
	}
}
