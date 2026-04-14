using ApplicationLayer.DTO;

namespace ApplicationLayer.Group.Create;

public sealed record CreateGroupResultDto(Guid GroupId, IReadOnlyList<SimpleUserDto> Members);