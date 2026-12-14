namespace NuanceLabs.Api.Test.Support;

internal static class ExceptionAssertions
{
	/// <summary>Asserts the details only a safety refusal, a limit or a too-long prompt carries are all absent.</summary>
	internal static void ShouldHaveNoSpecialDetails(this NuanceLabsApiException exception)
	{
		exception.ErrorType.Should().BeNull();
		exception.SafetyError.Should().BeNull();
		exception.Active.Should().BeNull();
		exception.Limit.Should().BeNull();
		exception.RenewsAt.Should().BeNull();
		exception.MaxCharacters.Should().BeNull();
	}
}
