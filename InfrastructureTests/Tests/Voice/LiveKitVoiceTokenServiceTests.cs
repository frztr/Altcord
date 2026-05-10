using System.IdentityModel.Tokens.Jwt;
using Domain.Aggregates.CallAggregate;
using Infrastructure.Voice;
using Microsoft.Extensions.Options;

namespace InfrastructureTests.Tests.Voice;

public sealed class LiveKitVoiceTokenServiceTests
{
    [Fact]
    public void CreateJoinTokenIsNonEmptyJwtAndRoomContainsChatGuid()
    {
        var options = Options.Create(new LiveKitOptions
        {
            ApiKey = "devkey",
            ApiSecret = "0123456789012345678901234567890123456789",
            PublicUrl = "ws://test"
        });
        var sut = new LiveKitVoiceTokenService(options);
        var chatId = new CallId(Guid.NewGuid());
        string token = sut.CreateJoinToken("identity1", "User", chatId);
        Assert.False(string.IsNullOrWhiteSpace(token));
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        string payloadJson = jwt.Payload.SerializeToJson();
        string expectedRoom = $"altcord-r-{chatId.Value:N}";
        Assert.Contains(expectedRoom, payloadJson, StringComparison.Ordinal);
    }
}
