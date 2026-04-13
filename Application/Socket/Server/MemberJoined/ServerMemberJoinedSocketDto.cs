using ApplicationLayer.DTO;

namespace ApplicationLayer.Socket.Server.MemberJoined;

public sealed record ServerMemberJoinedSocketDto(Guid ServerId, SimpleUserDto User);