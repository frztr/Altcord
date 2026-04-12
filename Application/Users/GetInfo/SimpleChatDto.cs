using ApplicationLayer.DTO;

namespace ApplicationLayer.Users.GetInfo;

public record SimpleChatDto(Guid ChatId, String ChatType, List<SimpleUserDto> Users);