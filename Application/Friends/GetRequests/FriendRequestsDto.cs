using ApplicationLayer.DTO;

namespace ApplicationLayer.Friends.GetRequests;

public sealed record FriendRequestsDto(
    IReadOnlyList<SimpleUserDto> Incoming,
    IReadOnlyList<SimpleUserDto> Outgoing);