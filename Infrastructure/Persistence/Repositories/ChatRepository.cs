using ApplicationLayer.DTO;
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
            _ => FindByGuid(id.Value)
        };

    private IChat? FindByGuid(Guid guid) =>
        (IChat?)textRepo.FindById(new TextChannelId(guid))
        ?? (IChat?)voiceRepo.FindById(new VoiceChannelId(guid))
        ?? (IChat?)roomRepo.FindById(new GroupId(guid))
        ?? roomRepo.FindById(new DialogueId(guid));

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
        List<UserRoomRow> dialogueRooms = await db.Set<DialogueUserEntity>()
            .Where(x => x.UserId == userId)
            .Select(x => new UserRoomRow(x.DialogueId, "dialogue"))
            .ToListAsync();
        List<UserRoomRow> groupRooms = await db.Set<GroupUserEntity>()
            .Where(x => x.UserId == userId)
            .Select(x => new UserRoomRow(x.GroupId, "group"))
            .ToListAsync();
        List<UserRoomRow> userRooms = dialogueRooms
            .Concat(groupRooms)
            .ToList();
        if (userRooms.Count == 0)
        {
            return [];
        }

        List<Guid> roomIds = userRooms
            .Select(x => x.RoomId)
            .Distinct()
            .ToList();
        List<RoomUserRow> dialogueUsers = await db.Set<DialogueUserEntity>()
            .Where(x => roomIds.Contains(x.DialogueId))
            .Join(
                db.Users,
                link => link.UserId,
                user => user.Id,
                (link, user) => new RoomUserRow(
                    link.DialogueId,
                    new SimpleUserDto(user.Id.Value, user.Name)))
            .ToListAsync();
        List<RoomUserRow> groupUsers = await db.Set<GroupUserEntity>()
            .Where(x => roomIds.Contains(x.GroupId))
            .Join(
                db.Users,
                link => link.UserId,
                user => user.Id,
                (link, user) => new RoomUserRow(
                    link.GroupId,
                    new SimpleUserDto(user.Id.Value, user.Name)))
            .ToListAsync();
        List<RoomUserRow> roomUsers = dialogueUsers
            .Concat(groupUsers)
            .ToList();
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