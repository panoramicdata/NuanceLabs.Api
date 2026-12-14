using NuanceLabs.Api.Interfaces;

namespace NuanceLabs.Api;

public sealed partial class NuanceLabsSessionClient
{
	/// <summary>The conversation, from the session side (<c>conversation</c>, <c>conversation/{id}</c>, <c>conversation/{id}/events</c>, <c>conversation/{id}/abandon</c>).</summary>
	public ISessionConversations Conversations => field ??= For<ISessionConversations>();
}
