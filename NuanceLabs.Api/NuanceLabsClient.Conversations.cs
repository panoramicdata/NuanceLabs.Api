using NuanceLabs.Api.Interfaces;

namespace NuanceLabs.Api;

public sealed partial class NuanceLabsClient
{
	/// <summary>Conversations, from the server side (<c>conversations/active</c>, <c>conversation/{id}/transcript</c>, <c>conversation/{id}/end</c>).</summary>
	public IServerConversations Conversations => field ??= For<IServerConversations>();
}
