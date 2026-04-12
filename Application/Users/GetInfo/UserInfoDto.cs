using ApplicationLayer.DTO;

namespace ApplicationLayer.Users.GetInfo;

public sealed record UserInfoDto(
    Guid Id,
    string Name,
    List<SimpleUserDto> Friends,
    List<SimpleChatDto> Chats,
    List<UserServerDto> Servers);