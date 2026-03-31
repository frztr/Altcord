using Domain.Aggregates.Server;
using Domain.Aggregates.User;

namespace Infrastructure.Persistence.Entities;

public class UserServerMembershipEntity
{
    public UserId UserId { get; set; } = null!;
    public ServerId ServerId { get; set; } = null!;
}