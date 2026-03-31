using Domain.Aggregates.Chat;
using Domain.Aggregates.Dialogue;
using Domain.Aggregates.Group;
using Domain.Aggregates.Room;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.VoiceChannel;

namespace Infrastructure.Persistence.Mapping;

public static class PersistenceIdResolver
{
    public static (Guid id, ChatKindEntity kind) ToChatRef(IChatId chatId) =>
        chatId switch
        {
            TextChannelId x => (x.Value, ChatKindEntity.TextChannel),
            VoiceChannelId x => (x.Value, ChatKindEntity.VoiceChannel),
            DialogueId x => (x.Value, ChatKindEntity.Dialogue),
            GroupId x => (x.Value, ChatKindEntity.Group),
            _ => throw new NotSupportedException($"Unsupported chat id type: {chatId.GetType().Name}")
        };
    public static IChatId ToChatId(Guid id, ChatKindEntity kind) =>
        kind switch
        {
            ChatKindEntity.TextChannel => new TextChannelId(id),
            ChatKindEntity.VoiceChannel => new VoiceChannelId(id),
            ChatKindEntity.Dialogue => new DialogueId(id),
            ChatKindEntity.Group => new GroupId(id),
            _ => throw new NotSupportedException($"Unsupported chat kind: {kind}")
        };
    public static (Guid id, RoomKindEntity kind) ToRoomRef(RoomId roomId) =>
        roomId switch
        {
            DialogueId x => (x.Value, RoomKindEntity.Dialogue),
            GroupId x => (x.Value, RoomKindEntity.Group),
            _ => throw new NotSupportedException($"Unsupported room id type: {roomId.GetType().Name}")
        };
    public static RoomId ToRoomId(Guid id, RoomKindEntity kind) =>
        kind switch
        {
            RoomKindEntity.Dialogue => new DialogueId(id),
            RoomKindEntity.Group => new GroupId(id),
            _ => throw new NotSupportedException($"Unsupported room kind: {kind}")
        };
}