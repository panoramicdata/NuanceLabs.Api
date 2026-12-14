using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models.SessionTokens;

/// <summary>The camera input of a Nuance Live session (<c>interface_setup.video.input</c>).</summary>
public sealed class VideoInputSetup
{
	/// <summary>
	/// <see langword="false"/> keeps the persona from using the camera your page publishes (<c>camera</c>). Left out, the
	/// persona uses it.
	/// </summary>
	[JsonPropertyName("camera")]
	public bool? Camera { get; init; }
}
