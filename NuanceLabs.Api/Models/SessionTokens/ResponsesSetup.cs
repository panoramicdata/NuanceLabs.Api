using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.SessionTokens;

/// <summary>The tools of a <see cref="DelegationType.Responses"/> delegation (<c>interface_setup.delegation.responses</c>).</summary>
public sealed class ResponsesSetup
{
	/// <summary>Required by the service: any non-empty name, such as <c>default</c> (<c>model</c>).</summary>
	[JsonPropertyName("model")]
	public string? Model { get; init; }

	/// <summary>How to use each tool and how to answer with what comes back (<c>instructions</c>; up to 65,536 characters).</summary>
	[JsonPropertyName("instructions")]
	public string? Instructions { get; init; }

	/// <summary>The tools: up to 128 are listed and the first 16 valid ones run (<c>tools</c>). A tool that breaks a limit is dropped with a token warning.</summary>
	[JsonPropertyName("tools")]
	public IReadOnlyList<ToolDefinition>? Tools { get; init; }
}
