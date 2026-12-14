namespace NuanceLabs.Api.Realtime;

/// <summary>
/// <c>session.usage.updated</c>: the total seconds used so far, sent every 15 seconds. The documentation does not name the
/// field that holds the seconds, so it is not modelled: read it from <see cref="Models.NuanceLabsObject.AdditionalProperties"/>.
/// </summary>
public sealed class UsageUpdatedEvent : RealtimeEvent;
