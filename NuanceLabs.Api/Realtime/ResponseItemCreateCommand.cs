using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>response.item.create</c>: adds a tool's result, or the user's typed words. Follow it with a
/// <see cref="ResponseCreateCommand"/> to have the persona answer. Requires a <c>responses</c> delegation.
/// </summary>
public sealed class ResponseItemCreateCommand() : RealtimeCommand("response.item.create")
{
	/// <summary>The item (<c>item</c>).</summary>
	[JsonPropertyName("item")]
	public required ResponseItemInput Item { get; init; }
}
