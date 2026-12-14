namespace NuanceLabs.Api.Realtime;

/// <summary>
/// Joins the <see cref="MessagePartEvent"/> packets of one large event back into the event they carry. Feed it every event
/// of a conversation, in the order it arrived, and use what it returns: whole events pass through, parts are held until the
/// last one arrives. One instance per conversation; it is not thread-safe.
/// </summary>
/// <remarks>
/// As the documentation says, if another message comes between parts, or a part arrives out of order, the event being
/// joined is dropped. A part with index 0 always starts a new event.
/// </remarks>
public sealed class MessagePartReassembler
{
	private readonly List<string> _parts = [];

	/// <summary>Takes the next event of the conversation.</summary>
	/// <param name="realtimeEvent">The event that just arrived.</param>
	/// <returns>
	/// The event to act on: <paramref name="realtimeEvent"/> itself when it is not a part; the joined event when it is the last
	/// part of a series; otherwise <see langword="null"/> (a part is held, or the series was dropped, or the joined text was
	/// not an event).
	/// </returns>
	public RealtimeEvent? Accept(RealtimeEvent realtimeEvent)
	{
		ArgumentNullException.ThrowIfNull(realtimeEvent);
		if (realtimeEvent is not MessagePartEvent part)
		{
			_parts.Clear();
			return realtimeEvent;
		}

		if (part.Index != _parts.Count)
		{
			_parts.Clear();
			if (part.Index != 0)
			{
				return null;
			}
		}

		_parts.Add(part.Text ?? string.Empty);
		if (part.Index < part.Count - 1)
		{
			return null;
		}

		var json = string.Concat(_parts);
		_parts.Clear();
		return RealtimeEvents.TryRead(json, out var whole) ? whole : null;
	}

	/// <summary>Reads <paramref name="json"/> as an event and takes it as <see cref="Accept(RealtimeEvent)"/> does.</summary>
	/// <param name="json">The JSON of the packet that just arrived.</param>
	/// <returns>See <see cref="Accept(RealtimeEvent)"/>.</returns>
	/// <exception cref="System.Text.Json.JsonException"><paramref name="json"/> is not a JSON object.</exception>
	public RealtimeEvent? Accept(string json) => Accept(RealtimeEvents.Read(json));
}
