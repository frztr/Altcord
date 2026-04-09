namespace ApplicationLayer.InviteLinks.Create;

public sealed record CreatedInviteLinkDto(
    Guid InviteLinkId,
    Guid ServerId,
    DateTime? Expired
);