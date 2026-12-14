using System.Text.Json.Serialization;
using NuanceLabs.Api.Models;

namespace NuanceLabs.Api.Realtime;

/// <summary>One part of the content of an assistant message, such as <c>{"type":"output_text","text":"..."}</c>.</summary>
public sealed class ResponseContentPart : NuanceLabsObject
{
	/// <summary>The part's type (<c>type</c>), such as <c>output_text</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The part's text (<c>text</c>).</summary>
	[JsonPropertyName("text")]
	public string? Text { get; init; }
}
