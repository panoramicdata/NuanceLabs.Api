using System.Text.Json;
using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Models;

/// <summary>
/// The base of response models: every JSON property the model does not declare is kept in
/// <see cref="AdditionalProperties"/>, so nothing Nuance Labs sends is lost.
/// </summary>
public abstract class NuanceLabsObject
{
	/// <summary>The properties this model does not declare, by their JSON name.</summary>
	[JsonExtensionData]
	public IDictionary<string, JsonElement> AdditionalProperties { get; init; } = new Dictionary<string, JsonElement>();
}
