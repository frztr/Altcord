using ApplicationLayer.Users.GetInfo;
using Domain.Aggregates.Chat;
using Domain.Aggregates.Dialogue;
using Domain.Aggregates.Group;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Errors;
using Domain.Repositories;
using Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class ChatRepository(
    ITextChannelRepository textRepo,
    IVoiceChannelRepository voiceRepo,
    IRoomRepository roomRepo,
    AppDbContext db) : IChatRepository, IUserChatReadService
{
    public IChatId GetNextId() =>
        throw new NotSupportedException("Use typed repos: text/voice/room.");

    public IChat GetById(IChatId id) =>
        FindById(id) ?? throw new EntityNotFoundException(typeof(IChat), id);

    public IChat? FindById(IChatId id) =>
        id switch
        {
            TextChannelId textChannelId => textRepo.FindById(textChannelId),
            VoiceChannelId voiceChannelId => voiceRepo.FindById(voiceChannelId),
            DialogueId dialogueId => roomRepo.FindById(dialogueId),
            GroupId groupId => roomRepo.FindById(groupId),
            _ => null
        };

    public IEnumerable<IChat> GetAllById(IEnumerable<IChatId> ids) =>
        ids.Select(FindById).Where(x => x is not null)!;

    public void Add(IChat aggregate)
    {
        switch (aggregate)
        {
            case TextChannel textChannel: textRepo.Add(textChannel); break;
            case VoiceChannel voiceChannel: voiceRepo.Add(voiceChannel); break;
            case Domain.Aggregates.Room.Room room: roomRepo.Add(room); break;
            default: throw new NotSupportedException($"Unsupported chat type: {aggregate.GetType().Name}");
        }
    }

    public void Delete(IChat aggregate)
    {
        switch (aggregate)
        {
            case TextChannel textChannel: textRepo.Delete(textChannel); break;
            case VoiceChannel voiceChannel: voiceRepo.Delete(voiceChannel); break;
            case Domain.Aggregates.Room.Room room: roomRepo.Delete(room); break;
            default: throw new NotSupportedException($"Unsupported chat type: {aggregate.GetType().Name}");
        }
    }

    public void Save(IChat aggregate)
    {
        switch (aggregate)
        {
            case TextChannel textChannel: textRepo.Save(textChannel); break;
            case VoiceChannel voiceChannel: voiceRepo.Save(voiceChannel); break;
            case Domain.Aggregates.Room.Room room: roomRepo.Save(room); break;
            default: throw new NotSupportedException($"Unsupported chat type: {aggregate.GetType().Name}");
        }
    }

    private sealed record UserRoomRow(Guid RoomId, string ChatType);

    private sealed record RoomUserRow(Guid RoomId, SimpleUserDto User);

    public async Task<IReadOnlyList<SimpleChatDto>> GetChatsByUser(UserId userId)
    {
        ArgumentNullException.ThrowIfNull(userId);
        IQueryable<RoomUserEntity> userRoomLinks = db.Set<RoomUserEntity>()
            .Where(roomUser => roomUser.UserId == userId);
        IQueryable<Guid> dialogueRoomIds = userRoomLinks
            .Join(
                db.Dialogues,
                roomUser => roomUser.RoomId,
                dialogue => dialogue.Id,
                (roomUser, dialogue) => roomUser.RoomId);
        IQueryable<Guid> groupRoomIds = userRoomLinks
            .Join(
                db.Groups,
                roomUser => roomUser.RoomId,
                group => group.Id,
                (roomUser, group) => roomUser.RoomId);
        List<UserRoomRow> userRooms = await dialogueRoomIds
            .Select(roomId => new { RoomId = roomId, ChatType = "dialogue" })
            .Concat(groupRoomIds.Select(roomId => new { RoomId = roomId, ChatType = "group" }))
            .Select(x => new UserRoomRow(x.RoomId, x.ChatType))
            .ToListAsync();
        if (userRooms.Count == 0)
        {
            return [];
        }

        List<Guid> roomIds = userRooms.Select(x => x.RoomId).Distinct().ToList();
        List<RoomUserRow> roomUsers = await
            db.Set<RoomUserEntity>()
                .Where(roomUser => roomIds.Contains(roomUser.RoomId))
                .Join(
                    db.Users,
                    roomUser => roomUser.UserId,
                    user => user.Id,
                    (roomUser, user) => new RoomUserRow(
                        roomUser.RoomId,
                        new SimpleUserDto(user.Id.Value, user.Name)))
                .ToListAsync();

        Dictionary<Guid, List<SimpleUserDto>> usersByRoom = roomUsers
            .GroupBy(x => x.RoomId)
            .ToDictionary(
                group => group.Key,
                group => group.Select(item => item.User).ToList());
        IReadOnlyList<SimpleChatDto> result = userRooms
            .Select(room => new SimpleChatDto(
                room.RoomId,
                room.ChatType,
                usersByRoom.GetValueOrDefault(room.RoomId, [])))
            .ToList();
        return result;
    }
}