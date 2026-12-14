using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using NuanceLabs.Api.Realtime;

namespace NuanceLabs.Api.Realtime;

/// <summary>
/// Reads the JSON of one data-channel message as the <see cref="RealtimeEvent"/> its <c>type</c> names. Tolerant: an event of
/// an unknown type, or one whose fields have the wrong shape, reads as <see cref="UnknownRealtimeEvent"/> with its raw JSON;
/// unknown fields are kept in <see cref="Models.NuanceLabsObject.AdditionalProperties"/>.
/// </summary>
/// <remarks>
/// Each LiveKit data packet on the <see cref="RealtimeProtocol.DataTopic"/> topic (and the <c>clock_sync_ping</c> on
/// <see cref="RealtimeProtocol.ClockSyncTopic"/>) is one event's JSON in UTF-8. Receiving the packet is the caller's job. Feed
/// each event to a <see cref="MessagePartReassembler"/> if the events may be large.
/// </remarks>
public static class RealtimeEvents
{
	/// <summary>Reads one event from JSON text.</summary>
	/// <param name="json">The event's JSON.</param>
	/// <returns>The event.</returns>
	/// <exception cref="JsonException"><paramref name="json"/> is not a JSON object.</exception>
	public static RealtimeEvent Read(string json)
	{
		ArgumentNullException.ThrowIfNull(json);
		return JsonSerializer.Deserialize<RealtimeEvent>(json, NuanceLabsJson.Options)
			?? throw new JsonException("An event must be a JSON object, not null.");
	}

	/// <summary>Reads one event from the UTF-8 JSON of a data packet.</summary>
	/// <param name="utf8Json">The packet's payload.</param>
	/// <returns>The event.</returns>
	/// <exception cref="JsonException"><paramref name="utf8Json"/> is not a JSON object.</exception>
	public static RealtimeEvent Read(ReadOnlySpan<byte> utf8Json)
		=> JsonSerializer.Deserialize<RealtimeEvent>(utf8Json, NuanceLabsJson.Options)
			?? throw new JsonException("An event must be a JSON object, not null.");

	/// <summary>Reads one event from JSON text, reporting failure instead of throwing.</summary>
	/// <param name="json">The event's JSON.</param>
	/// <param name="realtimeEvent">The event, when this returns <see langword="true"/>.</param>
	/// <returns><see langword="true"/> when <paramref name="json"/> is a JSON object.</returns>
	public static bool TryRead(string? json, [NotNullWhen(true)] out RealtimeEvent? realtimeEvent)
	{
		realtimeEvent = null;
		if (json is null)
		{
			return false;
		}

		try
		{
			realtimeEvent = Read(json);
			return true;
		}
		catch (JsonException)
		{
			return false;
		}
	}
}
