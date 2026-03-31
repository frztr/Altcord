using Domain.Aggregates.Chat;
using Domain.Aggregates.Dialogue;
using Domain.Aggregates.Group;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.VoiceChannel;
using Domain.Errors;
using Domain.Repositories;

namespace Infrastructure.Persistence.Repositories;

public sealed class ChatRepository(
    ITextChannelRepository textRepo,
    IVoiceChannelRepository voiceRepo,
    IRoomRepository roomRepo) : IChatRepository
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
}