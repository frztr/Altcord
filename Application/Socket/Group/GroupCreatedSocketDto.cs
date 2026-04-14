using ApplicationLayer.DTO;

namespace ApplicationLayer.Socket.Group;

public sealed record GroupCreatedSocketDto(
    Guid GroupId,
    IReadOnlyList<SimpleUserDto> Members
);