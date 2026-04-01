using Domain.Aggregates.User;

namespace ApplicationLayer.Users.GetInfo;

public interface IUserChatReadService
{
    Task<IReadOnlyList<SimpleChatDto>> GetChatsByUser(UserId userId);
}