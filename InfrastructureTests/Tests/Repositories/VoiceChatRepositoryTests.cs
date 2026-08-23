using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Dialogue;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.VoiceChat;
using Domain.Repositories;
using Testing.Fixtures;

namespace InfrastructureTests.Tests.Repositories;

public sealed class VoiceChatRepositoryTests(PostgresFixture postgresFixture) : RepositoryTestBase(postgresFixture)
{
    private IVoiceChatRepository VoiceChatRepository => Get<IVoiceChatRepository>();
    private ICallRepository CallRepository => Get<ICallRepository>();
    private IVoiceChannelRepository VoiceChannelRepository => Get<IVoiceChannelRepository>();
    private IRoomRepository RoomRepository => Get<IRoomRepository>();
    
    [Fact]
    public void FindByGuidReturnsCallWhenCallExists()
    {
        User u1 = SeedUser("a");
        User u2 = SeedUser("b");
        DialogueId dialogueId = new(Guid.NewGuid());
        RoomRepository.Add(Dialogue.Create(dialogueId, u1.Id, u2.Id, null).Value);
        CallId callId = CallRepository.GetNextId();
        Call call = Call.Create(callId, CallStatus.Idle, dialogueId).Value;
        CallRepository.Add(call);
        IVoiceChat? found = VoiceChatRepository.FindByGuid(callId.Value);
        Assert.NotNull(found);
        Assert.Same(callId, ((Call)found!).Id);
    }
    
    [Fact]
    public void FindByGuidReturnsVoiceChannelWhenChannelExistsAndNoCallWithSameGuid()
    {
        User owner = SeedUser();
        Domain.Aggregates.Server.Server server = SeedServer(owner.Id);
        VoiceChannelId channelId = VoiceChannelRepository.GetNextId();
        VoiceChannel channel = VoiceChannel.Create(channelId, "vc", server.Id).Value;
        VoiceChannelRepository.Add(channel);
        IVoiceChat? found = VoiceChatRepository.FindByGuid(channelId.Value);
        Assert.NotNull(found);
        Assert.IsType<VoiceChannel>(found);
        Assert.Equal(channelId, ((VoiceChannel)found!).Id);
    }
    
    [Fact]
    public void FindByGuidReturnsNullWhenNeitherExists() =>
        Assert.Null(VoiceChatRepository.FindByGuid(Guid.NewGuid()));
}