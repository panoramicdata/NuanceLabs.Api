using System.Text.Json;
using NuanceLabs.Api.Models.Conversations;

namespace NuanceLabs.Api.Serialization;

/// <summary>Reads a <see cref="SessionEvent"/> as the class its <c>type</c> names, or as <see cref="UnknownSessionEvent"/>.</summary>
internal sealed class SessionEventConverter() : EventConverter<SessionEvent>(Catalog)
{
	private static readonly EventCatalog<SessionEvent> Catalog = new(
		new Dictionary<string, Type>(StringComparer.Ordinal)
		{
			["queued"] = typeof(QueuedSessionEvent),
			["preparing"] = typeof(PreparingSessionEvent),
			["admitted"] = typeof(AdmittedSessionEvent),
			["started"] = typeof(StartedSessionEvent),
			["ended"] = typeof(EndedSessionEvent)
		},
		static (type, element) => new UnknownSessionEvent(
			type,
			element.TryGetProperty("id", out var id) && id.TryGetInt64(out var value) ? value : 0,
			element));
}
