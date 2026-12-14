namespace NuanceLabs.Api.Models.Conversations;

/// <summary>
/// A runtime is held for the conversation and is getting ready for it, which can take up to about half a minute
/// (<c>preparing</c>); <c>admitted</c> follows. Sent at most once.
/// </summary>
public sealed class PreparingSessionEvent : SessionEvent;
