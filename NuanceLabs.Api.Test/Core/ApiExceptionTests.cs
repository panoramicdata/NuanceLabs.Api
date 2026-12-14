using System.Net;

namespace NuanceLabs.Api.Test.Core;

public class ApiExceptionTests
{
	[Fact]
	public void WithoutAParsedBody_EveryBodyDerivedPropertyIsNull()
	{
		var exception = new NuanceLabsApiException(HttpStatusCode.BadGateway, "bad gateway", null, null, null);

		exception.StatusCode.Should().Be(HttpStatusCode.BadGateway);
		exception.Message.Should().Be("bad gateway");
		exception.Body.Should().BeNull();
		exception.Code.Should().BeNull();
		exception.Detail.Should().BeNull();
		exception.ErrorType.Should().BeNull();
		exception.SafetyError.Should().BeNull();
		exception.Active.Should().BeNull();
		exception.Limit.Should().BeNull();
		exception.RenewsAt.Should().BeNull();
		exception.MaxCharacters.Should().BeNull();
		exception.RetryAfter.Should().BeNull();
		exception.RequestId.Should().BeNull();
	}

	[Fact]
	public void ABodyWithNeitherCodeNorSafetyError_HasNoCode()
		=> new NuanceLabsApiException(HttpStatusCode.BadRequest, "m", null, null, new NuanceLabs.Api.Models.Errors.NuanceLabsErrorBody()).Code.Should().BeNull();
}
