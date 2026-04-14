using ApplicationLayer.Users.GetInfo;
using Domain.Aggregates.Chat;
using Domain.Aggregates.Dialogue;
using Domain.Aggregates.User;
using Domain.Entities;
using Domain.Repositories;
using Domain.Utils;

namespace ApplicationLayer.Chat.Services;

public sealed class ChatTargetResolver(
    IChatRepository chatRepository,
    IUserRepository userRepository,
    IUserChatReadService userChatReadService,
    IRoomRepository roomRepository
) : IChatTargetResolver
{
    private sealed class AnyChatId(Guid id) : GuidIdentity(id), IChatId;

    public async Task<Result<IChat>> Resolve(
        User actor,
        Guid chatIdOrUserId,
        bool createDialogueIfMissing,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(actor);
        IChat? chat = chatRepository.FindById(new AnyChatId(chatIdOrUserId));
        if (chat is not null)
            return Result<IChat>.Success(chat);
        UserId otherUserId = new(chatIdOrUserId);
        if (otherUserId.Equals(actor.Id))
            return Result<IChat>.Failure("Нельзя создать диалог с самим собой.");
        User? otherUser = userRepository.FindById(otherUserId);
        if (otherUser is null)
            return Result<IChat>.Failure("Чат не найден.");
        IReadOnlyList<SimpleChatDto> actorChats = await userChatReadService.GetChatsByUser(actor.Id);
        SimpleChatDto? existingDialogue = actorChats.FirstOrDefault(chatDto =>
            chatDto.ChatType == "dialogue" &&
            chatDto.Users.Any(u => u.Id == otherUserId.Value));
        if (existingDialogue is not null)
        {
            IChat? existing = chatRepository.FindById(new AnyChatId(existingDialogue.ChatId));
            if (existing is not null)
                return Result<IChat>.Success(existing);
        }

        if (!createDialogueIfMissing)
            return Result<IChat>.Failure("Чат не найден.");
        Result<Dialogue> createDialogue = Dialogue.Create(
            roomRepository.GetNextDialogueId(),
            actor.Id,
            otherUser.Id,
            null);
        if (createDialogue.IsFailure)
            return Result<IChat>.Failure(createDialogue.Error);
        Dialogue dialogue = createDialogue.Value;
        chatRepository.Add(dialogue);
        return Result<IChat>.Success(dialogue);
    }
}