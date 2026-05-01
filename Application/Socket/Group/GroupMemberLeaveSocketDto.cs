namespace ApplicationLayer.Socket.Group;

public sealed record GroupMemberLeaveSocketDto(
    Guid GroupId,
    Guid UserId
);