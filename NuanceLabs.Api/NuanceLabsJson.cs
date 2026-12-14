using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using NuanceLabs.Api.Serialization;

namespace NuanceLabs.Api;

/// <summary>Shared <see cref="JsonSerializerOptions"/> for Nuance Labs payloads.</summary>
/// <remarks>
/// Nuance Labs names fields in snake_case (<c>expires_at</c>, <c>end_user_id</c>), so property names not
/// given by <see cref="JsonPropertyNameAttribute"/> are written in snake_case and read case-insensitively. Values are read
/// tolerantly: booleans as <c>true</c>, <c>1</c> or <c>"yes"</c>, numbers as strings (sometimes empty), timestamps as
/// ISO 8601 or epoch seconds, and unrecognised enum names as the enum's default (<c>Unknown</c>). A JSON <c>null</c> for
/// a collection property keeps the property's initial value (typically <c>[]</c>).
/// </remarks>
public static class NuanceLabsJson
{
	/// <summary>
	/// The options used by both clients, and by the <c>NuanceLabs.Api.Realtime</c> models. They are read-only: copy them
	/// (<c>new JsonSerializerOptions(NuanceLabsJson.Options)</c>) to customise.
	/// </summary>
	public static JsonSerializerOptions Options { get; } = Create();

	private static JsonSerializerOptions Create()
	{
		var options = new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
			PropertyNameCaseInsensitive = true,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			NumberHandling = JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.AllowNamedFloatingPointLiterals,
			TypeInfoResolver = new DefaultJsonTypeInfoResolver
			{
				Modifiers = { CollectionDefaults.KeepOnNull }
			},
		};
		options.Converters.Add(new TolerantBooleanConverter());
		options.Converters.Add(new TolerantNullableBooleanConverter());
		options.Converters.Add(new TolerantStringConverter());
		options.Converters.Add(new TolerantInt32Converter());
		options.Converters.Add(new TolerantNullableInt32Converter());
		options.Converters.Add(new TolerantInt64Converter());
		options.Converters.Add(new TolerantNullableInt64Converter());
		options.Converters.Add(new TolerantDoubleConverter());
		options.Converters.Add(new TolerantNullableDoubleConverter());
		options.Converters.Add(new TolerantDateTimeOffsetConverter());
		options.Converters.Add(new TolerantEnumConverterFactory());
		// Shared and static: lock it so no caller can change serialization for every client.
		options.MakeReadOnly();
		return options;
	}
}
