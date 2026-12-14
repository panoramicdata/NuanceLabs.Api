using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.SessionTokens;

/// <summary>A tool's policy: confirmation and safety resources.</summary>
public sealed class ToolPolicy
{
	/// <summary>
	/// <see langword="true"/> makes the persona check with the user and call the tool only after they clearly say yes
	/// (<c>confirm</c>). Use it for anything sensitive.
	/// </summary>
	[JsonPropertyName("confirm")]
	public bool? Confirm { get; init; }

	/// <summary>
	/// <see langword="true"/> marks a tool that gives a crisis or safety resource (<c>safety_resource</c>); the persona passes
	/// the answer on right away and reads out every number in it.
	/// </summary>
	[JsonPropertyName("safety_resource")]
	public bool? SafetyResource { get; init; }
}
