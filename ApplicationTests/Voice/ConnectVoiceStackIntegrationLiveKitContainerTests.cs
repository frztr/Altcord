using ApplicationLayer.Auth;
using ApplicationLayer.Voice.Connect;
using Domain.Aggregates.Client;
using Domain.Aggregates.Group;
using Domain.Aggregates.User;
using Domain.Repositories;
using Domain.Utils;
using MediatR;
using Testing.Fixtures;

namespace ApplicationTests.Voice;

public sealed class ConnectVoiceStackIntegrationLiveKitContainerTests(VoiceStackFixture fixture)
    : AbstractVoiceStackIntegrationTests(fixture)
{
    IUserRepository UserRepository => GetService<IUserRepository>();
    IClientRepository ClientRepository => GetService<IClientRepository>();
    IRoomRepository RoomRepository => GetService<IRoomRepository>();
    IMediator Mediator => GetService<IMediator>();
    
    [Fact]
    public async Task ConnectVoiceUsesLiveKitContainerUrl()
    {
        ICurrentUser current = GetService<ICurrentUser>();
        UserId userId = current.GetRequiredUserId();
        UserRepository.Add(User.Create(userId, "voice-user", string.Empty).Value);
        ClientId clientId = ClientRepository.GetNextId();
        ClientRepository.Add(Client.Create(clientId, userId).Value);
        GroupId groupId = RoomRepository.GetNextGroupId();
        RoomRepository.Add(Domain.Aggregates.Group.Group.Create(groupId, [userId], activeCall: null).Value);
        Result<ConnectVoiceResponse> result = await Mediator.Send(
            new ConnectVoiceCommand(clientId.Value, groupId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Equal(fixture.LiveKitPublicWsUrl, result.Value.LiveKitUrl);
        Assert.False(string.IsNullOrWhiteSpace(result.Value.Token));
        Assert.NotEqual(Guid.Empty, result.Value.VoiceChatId);
    }
}


