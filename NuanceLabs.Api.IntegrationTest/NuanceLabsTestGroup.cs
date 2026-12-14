namespace NuanceLabs.Api.IntegrationTest;

/// <summary>
/// Shares one <see cref="NuanceLabsFixture"/> across every integration test class. Collections run one at a time
/// (<c>xunit.runner.json</c>), so the description round trip never races a read.
/// </summary>
[CollectionDefinition(Name)]
public sealed class NuanceLabsTestGroup : ICollectionFixture<NuanceLabsFixture>
{
	internal const string Name = "NuanceLabs";
}
