using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// The <c>item</c> of a <see cref="ResponseItemCreateCommand"/>: a tool's result, or the user's typed words. Both need tools
/// on (<c>responses</c> delegation). Build one with <see cref="UserMessage(string)"/> or
/// <see cref="FunctionCallOutput(string, string)"/>.
/// </summary>
public sealed class ResponseItemInput
{
	/// <summary>The item's type (<c>type</c>): <c>message</c> or <c>function_call_output</c>.</summary>
	[JsonPropertyName("type")]
	public required string Type { get; init; }

	/// <summary>For a typed message, <c>user</c> (<c>role</c>); no other role is supported.</summary>
	[JsonPropertyName("role")]
	public string? Role { get; init; }

	/// <summary>For a typed message, what the user typed (<c>content</c>; up to 24,000 characters).</summary>
	[JsonPropertyName("content")]
	public string? Content { get; init; }

	/// <summary>For a tool result, the <see cref="ResponseItem.CallId"/> of the call it answers (<c>call_id</c>).</summary>
	[JsonPropertyName("call_id")]
	public string? CallId { get; init; }

	/// <summary>For a tool result, the result (<c>output</c>; up to 24,000 characters): text, or JSON text. To report a failure, send an error such as <c>{"error":{"message":"Card declined"}}</c>.</summary>
	[JsonPropertyName("output")]
	public string? Output { get; init; }

	/// <summary>For a tool result, <see langword="false"/> keeps the persona from talking about the result (<c>reply</c>).</summary>
	[JsonPropertyName("reply")]
	public bool? Reply { get; init; }

	/// <summary>An item for what the user typed. Typed messages do not show up in the transcript events, so show them yourself.</summary>
	/// <param name="text">What the user typed.</param>
	/// <returns>The item.</returns>
	public static ResponseItemInput UserMessage(string text)
		=> new() { Type = "message", Role = "user", Content = text };

	/// <summary>An item for a tool's result.</summary>
	/// <param name="callId">The id of the call it answers.</param>
	/// <param name="output">The result.</param>
	/// <returns>The item.</returns>
	public static ResponseItemInput FunctionCallOutput(string callId, string output)
		=> new() { Type = "function_call_output", CallId = callId, Output = output };

	/// <summary>An item for a tool's result, saying whether the persona should talk about it.</summary>
	/// <param name="callId">The id of the call it answers.</param>
	/// <param name="output">The result.</param>
	/// <param name="reply"><see langword="false"/> keeps the persona from talking about the result.</param>
	/// <returns>The item.</returns>
	public static ResponseItemInput FunctionCallOutput(string callId, string output, bool reply)
		=> new() { Type = "function_call_output", CallId = callId, Output = output, Reply = reply };
}
