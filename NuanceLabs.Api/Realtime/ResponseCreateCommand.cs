using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>response.create</c>: asks the persona to speak now, or, after <see cref="ResponseItemCreateCommand"/>, to continue with
/// your tool results or the user's typed words. The persona waits for the user to speak first, so send it when the
/// conversation starts if you want the persona to open. If the persona is already speaking, it finishes first.
/// </summary>
public sealed class ResponseCreateCommand() : RealtimeCommand("response.create")
{
	/// <summary>The optional instructions for this reply (<c>response</c>).</summary>
	[JsonPropertyName("response")]
	public ResponseCreateOptions? Response { get; init; }
}
