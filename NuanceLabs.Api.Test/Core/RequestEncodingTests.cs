using Refit;
using System.Text.Json.Serialization;
using NuanceLabs.Api.Models;
using NuanceLabs.Api.Test.Support;

namespace NuanceLabs.Api.Test.Core;

/// <summary>Pins how Refit and the Nuance Labs serializer encode paths, query strings and request bodies.</summary>
public class RequestEncodingTests
{
	public interface IProbeApi
	{
		[Get("probes")]
		Task<ProbePage> ListAsync([Query] ProbeListOptions? options, CancellationToken cancellationToken);

		[Get("probes/{id}/members/{member}")]
		Task<ProbeObject> GetAsync(Guid id, string member, CancellationToken cancellationToken);

		[Post("probes")]
		Task CreateAsync([Body] ProbeCreateRequest request, CancellationToken cancellationToken);

		[Get("probes/export")]
		Task<string> ExportAsync(CancellationToken cancellationToken);
	}

	public enum ProbeOrder
	{
		Unknown,

		[JsonStringEnumMemberName("created")]
		Created,

		[JsonStringEnumMemberName("updated")]
		Updated
	}

	public sealed class ProbeListOptions
	{
		[AliasAs("after")]
		public long? After { get; set; }

		[AliasAs("search")]
		public string? Search { get; set; }

		[AliasAs("order")]
		public ProbeOrder? Order { get; set; }

		[AliasAs("since")]
		public DateTimeOffset? Since { get; set; }

		[AliasAs("open")]
		public bool? Open { get; set; }
	}

	public sealed class ProbePage : NuanceLabsObject
	{
		[JsonPropertyName("probes")]
		public IReadOnlyList<ProbeObject> Probes { get; init; } = [];
	}

	public sealed class ProbeCreateRequest
	{
		public required string Subject { get; init; }

		public long? ServiceId { get; init; }

		public string? EndUserId { get; init; }
	}

	private static (IProbeApi Probe, StubHandler Stub, NuanceLabsClient Client) Create(string response = """{"probes":[]}""")
	{
		var stub = TestClient.Stub(response);
		var client = TestClient.Create(stub);
		return (client.For<IProbeApi>(), stub, client);
	}

	private static CancellationToken Ct => TestContext.Current.CancellationToken;

	[Fact]
	public async Task ListOptions_AreFlattenedIntoTheQuery()
	{
		var (probe, stub, client) = Create();
		using (client)
		{
			await probe.ListAsync(
				new ProbeListOptions
				{
					After = 1792529097555620,
					Search = "disk & power",
					Order = ProbeOrder.Updated,
					Since = new DateTimeOffset(2026, 1, 2, 4, 4, 5, TimeSpan.FromHours(1)),
					Open = false
				},
				Ct);
		}

		Uri.UnescapeDataString(stub.Calls[0].Uri.Query).Should().Be(
			"?after=1792529097555620&search=disk & power&order=updated&since=2026-01-02T03:04:05Z&open=false");
		stub.Calls[0].Uri.Query.Should().Contain("search=disk%20%26%20power");
	}

	[Fact]
	public async Task NullListOptions_SendNoQuery()
	{
		var (probe, stub, client) = Create();
		using (client)
		{
			await probe.ListAsync(null, Ct);
		}

		stub.Calls[0].ShouldBe(HttpMethod.Get, "/probes");
	}

	[Theory]
	[InlineData("ops@example.com", "/probes/0f8fad5b-d9cb-469f-a165-70867728950e/members/ops%40example.com")]
	[InlineData("first+tag@example.com", "/probes/0f8fad5b-d9cb-469f-a165-70867728950e/members/first%2Btag%40example.com")]
	[InlineData("a/b c", "/probes/0f8fad5b-d9cb-469f-a165-70867728950e/members/a%2Fb%20c")]
	public async Task PathValues_AreOneEscapedSegment_AndGuidsAreLowerCase(string member, string path)
	{
		var (probe, stub, client) = Create("{}");
		using (client)
		{
			await probe.GetAsync(Guid.Parse("0F8FAD5B-D9CB-469F-A165-70867728950E"), member, Ct);
		}

		stub.Calls[0].Uri.AbsolutePath.Should().Be(path);
	}

	[Fact]
	public async Task Body_IsSentAsJson_WithSnakeCaseNames_OmittingNulls()
	{
		var (probe, stub, client) = Create("{}");
		using (client)
		{
			await probe.CreateAsync(new ProbeCreateRequest { Subject = "Disk alert", ServiceId = 42 }, Ct);
		}

		stub.Calls[0].ShouldBe(HttpMethod.Post, "/probes", body: """{"subject":"Disk alert","service_id":42}""");
	}

	[Fact]
	public async Task TextResponse_IsReturnedAsIs()
	{
		var (probe, _, client) = Create("plain text");
		using (client)
		{
			(await probe.ExportAsync(Ct)).Should().Be("plain text");
		}
	}

	[Fact]
	public async Task Response_ReadsAListAndKeepsUnmodelledFields()
	{
		var (probe, _, client) = Create("""{"probes":[{"id":1},{"id":2,"extra":true}],"next":"x"}""");
		using (client)
		{
			var page = await probe.ListAsync(null, Ct);

			page.Probes.Select(p => p.Id).Should().Equal(1, 2);
			page.AdditionalProperties.Keys.Should().Equal("next");
			page.Probes[1].AdditionalProperties.Keys.Should().Equal("extra");
		}
	}
}
