using Domain.Aggregates.Dialogue;
using Domain.Aggregates.User;
using Infrastructure.Persistence.Entities;

namespace Infrastructure.Persistence.Mapping;

public sealed class DialogueMapper : IEntityMapper<Dialogue, DialogueEntity>
{
    public DialogueEntity ToEntity(Dialogue domain) => new()
    {
        Id = domain.Id.Value,
        ActiveCallId = domain.ActiveCallId,
        Users = domain.Users
            .Select(u => new DialogueUserEntity { DialogueId = domain.Id.Value, UserId = u })
            .ToList()
    };

    public Dialogue ToDomain(DialogueEntity entity)
    {
        var users = entity.Users.Select(x => x.UserId).ToList();
        if (users.Count != 2) throw new InvalidOperationException("Dialogue requires exactly 2 users.");
        return Dialogue.Rehydrate(
            new DialogueId(entity.Id),
            users[0],
            users[1],
            entity.ActiveCallId
        ).UnwrapOrThrow("Dialogue");
    }

    public void ApplyToTracked(Dialogue domain, DialogueEntity tracked)
    {
        tracked.ActiveCallId = domain.ActiveCallId;
        HashSet<UserId> desired = domain.Users.ToHashSet();
        List<DialogueUserEntity> existing = tracked.Users.ToList();

        existing
            .Where(x => !desired.Contains(x.UserId))
            .ToList()
            .ForEach(row => tracked.Users.Remove(row));

        List<UserId> existingUserIds = existing.Select(x => x.UserId).ToList();

        desired.Where(x => !existingUserIds.Contains(x)).Select(userId => (new DialogueUserEntity()
        {
            UserId = userId,
            DialogueId = domain.Id.Value
        })).ToList().ForEach(userEntity => tracked.Users.Add(userEntity));
    }
}