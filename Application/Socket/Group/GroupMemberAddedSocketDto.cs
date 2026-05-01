namespace ApplicationLayer.Socket.Group;

public sealed record GroupMemberAddedSocketDto(
    Guid GroupId,
    Guid AddedBy,
    Guid UserId
);