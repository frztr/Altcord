using Domain.Aggregates.Chat;
using Domain.Aggregates.Dialogue;
using Domain.Aggregates.Group;
using Domain.Aggregates.Room;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.VoiceChannel;
using Infrastructure.Persistence.Mapping;
namespace InfrastructureTests.Tests.Mapping;
public sealed class PersistenceIdResolverTests
{
    [Fact]
    public void ChatIdRoundTripWorksForAllKinds()
    {
        List<IChatId> chatIds =
        [
            new TextChannelId(Guid.NewGuid()),
            new VoiceChannelId(Guid.NewGuid()),
            new DialogueId(Guid.NewGuid()),
            new GroupId(Guid.NewGuid())
        ];
        foreach (IChatId chatId in chatIds)
        {
            (Guid id, ChatKindEntity kind) = PersistenceIdResolver.ToChatRef(chatId);
            IChatId mapped = PersistenceIdResolver.ToChatId(id, kind);
            Assert.Equal(chatId.Value, mapped.Value);
            Assert.Equal(chatId.GetType(), mapped.GetType());
        }
    }
    
    [Fact]
    public void RoomIdRoundTripWorksForDialogueAndGroup()
    {
        List<RoomId> roomIds =
        [
            new DialogueId(Guid.NewGuid()),
            new GroupId(Guid.NewGuid())
        ];
        foreach (RoomId roomId in roomIds)
        {
            (Guid id, RoomKindEntity kind) = PersistenceIdResolver.ToRoomRef(roomId);
            RoomId mapped = PersistenceIdResolver.ToRoomId(id, kind);
            Assert.Equal(roomId.Value, mapped.Value);
            Assert.Equal(roomId.GetType(), mapped.GetType());
        }
    }
}