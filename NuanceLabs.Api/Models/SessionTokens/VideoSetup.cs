using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.SessionTokens;

/// <summary>The user's camera in a Nuance Live session (<c>interface_setup.video</c>).</summary>
public sealed class VideoSetup
{
	/// <summary>The camera input (<c>input</c>).</summary>
	[JsonPropertyName("input")]
	public VideoInputSetup? Input { get; init; }
}
