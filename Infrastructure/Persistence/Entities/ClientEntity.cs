using Domain.Aggregates.Client;
using Domain.Aggregates.User;

namespace Infrastructure.Persistence.Entities;

public class ClientEntity
{
    public ClientId Id { get; set; } = null!;
    public UserId UserId { get; set; } = null!;
    public VoiceChatKindEntity CurrentVoiceChatKind { get; set; } = VoiceChatKindEntity.None;
    public Guid? CurrentVoiceChatId { get; set; }
}