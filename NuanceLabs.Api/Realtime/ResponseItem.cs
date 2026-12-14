using System.Text.Json.Serialization;
using NuanceLabs.Api.Models;

namespace NuanceLabs.Api.Realtime;

/// <summary>An item of a tool request round: a tool call to answer, or an assistant message.</summary>
public sealed class ResponseItem : NuanceLabsObject
{
	/// <summary>The kind of item (<c>type</c>): <c>function_call</c> for a tool call, <c>message</c> for an assistant message.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>For a tool call, the id its result must name (<c>call_id</c>).</summary>
	[JsonPropertyName("call_id")]
	public string? CallId { get; init; }

	/// <summary>For a tool call, the tool's name as you listed it (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>
	/// For a tool call, its arguments as a JSON string (<c>arguments</c>). The persona chooses the arguments, so check them
	/// before you use them.
	/// </summary>
	[JsonPropertyName("arguments")]
	public string? Arguments { get; init; }

	/// <summary>For a message, who wrote it (<c>role</c>), such as <c>assistant</c>.</summary>
	[JsonPropertyName("role")]
	public string? Role { get; init; }

	/// <summary>For a message, its phase (<c>phase</c>): <c>final_answer</c> ends the tool request, <c>commentary</c> comes before a tool call.</summary>
	[JsonPropertyName("phase")]
	public string? Phase { get; init; }

	/// <summary>For a message, its content parts (<c>content</c>).</summary>
	[JsonPropertyName("content")]
	public IReadOnlyList<ResponseContentPart> Content { get; init; } = [];
}
