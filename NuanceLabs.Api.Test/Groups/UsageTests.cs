using System.Net;
using NuanceLabs.Api.Test.Support;

namespace NuanceLabs.Api.Test.Groups;

public class UsageTests
{
	private const string Response = """{"limits":{"concurrent_sessions":2,"daily_credits":1000,"api_keys":3,"hourly_conversations":40},"credits":{"used":10,"remaining":990,"renews_at":"2026-12-15T00:00:00Z"},"credit_balance":5,"available_credits":995,"active_sessions":1,"new_field":true}""";

	[Fact]
	public async Task GetAsync_GetsUsage()
	{
		var call = await TestClient.CaptureAsync((c, ct) => c.Usage.GetAsync(ct), Response);

		call.ShouldBe(HttpMethod.Get, "/usage");
	}

	[Fact]
	public async Task GetAsync_ReadsEveryField()
	{
		var usage = await TestClient.ReadAsync((c, ct) => c.Usage.GetAsync(ct), Response);

		usage.Limits!.ConcurrentSessions.Should().Be(2);
		usage.Limits.DailyCredits.Should().Be(1000);
		usage.Limits.ApiKeys.Should().Be(3);
		usage.Limits.HourlyConversations.Should().Be(40);
		usage.Credits!.Used.Should().Be(10);
		usage.Credits.Remaining.Should().Be(990);
		usage.Credits.RenewsAt.Should().Be(DateTimeOffset.Parse("2026-12-15T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture));
		usage.CreditBalance.Should().Be(5);
		usage.AvailableCredits.Should().Be(995);
		usage.ActiveSessions.Should().Be(1);
		usage.AdditionalProperties.Should().ContainKey("new_field");
	}

	[Fact]
	public async Task GetAsync_IsAllowedWhenReadOnly()
		=> (await ReadWhenReadOnlyAsync((c, ct) => c.Usage.GetAsync(ct), Response)).ActiveSessions.Should().Be(1);

	[Fact]
	public async Task GetAsync_MapsErrors()
		=> await TestClient.ShouldFailAsync((c, ct) => c.Usage.GetAsync(ct), HttpStatusCode.Forbidden, """{"detail":"No"}""", "No");
}
