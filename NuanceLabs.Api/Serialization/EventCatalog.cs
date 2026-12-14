using System.Text.Json;
using System.Text.Json.Serialization;

namespace NuanceLabs.Api.Serialization;

/// <summary>
/// The one tolerant reading rule behind every polymorphic event type (<c>SessionEvent</c> and <c>RealtimeEvent</c>): look at
/// the <c>type</c> string, read the matching class, and fall back to an "unknown" event that keeps the raw JSON when the type
/// is not known or the event does not have the shape its type promises.
/// </summary>
/// <typeparam name="TEvent">The base type of the events.</typeparam>
/// <param name="known">The classes by <c>type</c> string.</param>
/// <param name="unknown">Creates the fallback event from a type string and the event's JSON.</param>
internal sealed class EventCatalog<TEvent>(IReadOnlyDictionary<string, Type> known, Func<string, JsonElement, TEvent> unknown)
	where TEvent : class
{
	/// <summary>Reads one event. Throws <see cref="JsonException"/> only when <paramref name="element"/> is not a JSON object.</summary>
	public TEvent Read(JsonElement element, JsonSerializerOptions options)
	{
		if (element.ValueKind != JsonValueKind.Object)
		{
			throw new JsonException($"An event must be a JSON object, not a {element.ValueKind}.");
		}

		var type = element.TryGetProperty("type", out var property) && property.ValueKind == JsonValueKind.String
			? property.GetString()!
			: string.Empty;
		if (known.TryGetValue(type, out var concrete) && TryRead(element, concrete, options) is { } typed)
		{
			return typed;
		}

		return unknown(type, element.Clone());
	}

	private static TEvent? TryRead(JsonElement element, Type concrete, JsonSerializerOptions options)
	{
		try
		{
			return (TEvent?)element.Deserialize(concrete, options);
		}
		catch (JsonException)
		{
			// A known type with a field of the wrong shape is still an event the caller can inspect.
			return null;
		}
	}
}

/// <summary>The <see cref="JsonConverter{T}"/> over an <see cref="EventCatalog{TEvent}"/>.</summary>
/// <typeparam name="TEvent">The base type of the events.</typeparam>
/// <param name="catalog">The catalog that reads events.</param>
internal abstract class EventConverter<TEvent>(EventCatalog<TEvent> catalog) : JsonConverter<TEvent>
	where TEvent : class
{
	/// <inheritdoc />
	public override TEvent? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		using var document = JsonDocument.ParseValue(ref reader);
		return catalog.Read(document.RootElement, options);
	}

	/// <inheritdoc />
	public override void Write(Utf8JsonWriter writer, TEvent value, JsonSerializerOptions options)
		=> JsonSerializer.Serialize(writer, value, value.GetType(), options);
}
