using ApplicationLayer.Auth;
using ApplicationLayer.Common;
using ApplicationLayer.DTO;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Users.GetInfo;

public class GetInfoQueryHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IUserServersReadService userServersReadService,
    IUserFriendReadService userFriendReadService,
    IUserChatReadService userChatReadService
) : IRequestHandler<GetInfoQuery, Result<UserInfoDto>>
{
    public async Task<Result<UserInfoDto>> Handle(GetInfoQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(currentUser);

        UserId userId = currentUser.GetRequiredUserId();
        User? user = userRepository.FindById(userId);
        if (user is null) throw new EntityNotFoundException(typeof(User), userId);
        IReadOnlyList<UserServerDto> servers = await userServersReadService.GetUserServers(userId);
        ResultSet<SimpleUserDto> friends = await userFriendReadService.GetUserFriends(userId);
        IReadOnlyList<SimpleChatDto> chats = await userChatReadService.GetChatsByUser(userId);

        return Result<UserInfoDto>.Success(
            new UserInfoDto(user.Id.Value, user.Name, friends.Items, chats.ToList(), servers.ToList()));
    }
}