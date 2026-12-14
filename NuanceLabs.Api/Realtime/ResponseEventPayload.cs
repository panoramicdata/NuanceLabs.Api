using System.Text.Json.Serialization;
using NuanceLabs.Api.Models;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// The event nested in a <see cref="ResponseEvent"/>: <c>response.created</c>, <c>response.output_item.done</c>,
/// <c>response.output_text.delta</c>, <c>response.output_text.done</c>, <c>response.completed</c>, <c>response.failed</c> and
/// others. Fields not modelled here, such as the text of a delta, are in
/// <see cref="NuanceLabsObject.AdditionalProperties"/>.
/// </summary>
public sealed class ResponseEventPayload : NuanceLabsObject
{
	/// <summary>The nested event's type (<c>type</c>), such as <c>response.output_item.done</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The round, on the round's start, completion and failure (<c>response</c>).</summary>
	[JsonPropertyName("response")]
	public ResponseState? Response { get; init; }

	/// <summary>The item, on <c>response.output_item.done</c> (<c>item</c>).</summary>
	[JsonPropertyName("item")]
	public ResponseItem? Item { get; init; }

	/// <summary>The item a streamed text belongs to, on <c>response.output_text.delta</c> and <c>.done</c> (<c>item_id</c>).</summary>
	[JsonPropertyName("item_id")]
	public string? ItemId { get; init; }
}
