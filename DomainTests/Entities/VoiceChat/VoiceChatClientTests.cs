using Domain.Aggregates.Client;
using Domain.Aggregates.User;
using Domain.Entities.VoiceChat;
using Domain.Utils;

namespace DomainTests.Entities.VoiceChat;

public class VoiceChatClientTests
{
    [Fact]
    public void VoiceChatCreateFailureEmptyClientId()
    {
        Result<VoiceChatClient> voiceChatClientResult = VoiceChatClient.Create(new UserId(Guid.NewGuid()), null);
        Assert.True(voiceChatClientResult.IsFailure);
        Assert.Equal("Идентификатор клиента не может быть пустым.", voiceChatClientResult.Error);
    }

    [Fact]
    public void VoiceChatCreateFailureEmptyUserId()
    {
        Result<VoiceChatClient> voiceChatClientResult = VoiceChatClient.Create(null, new ClientId(Guid.NewGuid()));
        Assert.True(voiceChatClientResult.IsFailure);
        Assert.Equal("Идентификатор пользователя не может быть пустым.", voiceChatClientResult.Error);
    }
}