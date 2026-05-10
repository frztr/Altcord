using Domain.Aggregates.Dialogue;
using Domain.Aggregates.Group;
using Domain.Aggregates.Room;
using Domain.Errors;
using Domain.Repositories;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace Infrastructure.Persistence.Repositories;

public sealed class RoomRepository(AppDbContext db, DialogueMapper dialogueMapper, GroupMapper groupMapper)
    : IRoomRepository
{
    public RoomId GetNextId() =>
        throw new NotSupportedException("Use typed id creation (DialogueId/GroupId).");

    public IRoom GetById(RoomId id) =>
        FindById(id) ?? throw new EntityNotFoundException(typeof(IRoom), id);

    public GroupId GetNextGroupId() => new(Guid.NewGuid());
    public DialogueId GetNextDialogueId() => new(Guid.NewGuid());

    private IIncludableQueryable<DialogueEntity, ICollection<DialogueUserEntity>> GetDialogueBaseScope() =>
        db.Dialogues.Include(x => x.Users);

    private IIncludableQueryable<GroupEntity, ICollection<GroupUserEntity>> GetGroupBaseScope() =>
        db.Groups.Include(x => x.Users);

    public IRoom? FindById(RoomId id)
    {
        switch (id)
        {
            case DialogueId dialogueId:
            {
                DialogueEntity? dialogue = GetDialogueBaseScope()
                    .FirstOrDefault(x => Equals(x.Id, dialogueId.Value));
                return dialogue is null ? null : dialogueMapper.ToDomain(dialogue);
            }
            case GroupId groupId:
            {
                GroupEntity? group = GetGroupBaseScope()
                    .FirstOrDefault(x => Equals(x.Id, groupId.Value));
                return group is null ? null : groupMapper.ToDomain(group);
            }
            default:
                return null;
        }
    }

    public IEnumerable<IRoom> GetAllById(IEnumerable<RoomId> ids) =>
        ids.Select(FindById).Where(x => x is not null)!;

    public void Add(IRoom aggregate)
    {
        switch (aggregate)
        {
            case Dialogue dialogue:
                db.Dialogues.Add(dialogueMapper.ToEntity(dialogue));
                break;
            case Group group:
                db.Groups.Add(groupMapper.ToEntity(group));
                break;
            default:
                throw new NotSupportedException($"Unsupported room type: {aggregate.GetType().Name}");
        }

        db.SaveChanges();
    }

    public void Delete(IRoom aggregate)
    {
        switch (aggregate)
        {
            case Dialogue dialogue:
                DialogueEntity? dialogueEntity = db.Dialogues.FirstOrDefault(x => x.Id == dialogue.Id.Value);
                if (dialogueEntity is not null) db.Dialogues.Remove(dialogueEntity);
                break;
            case Group group:
                GroupEntity? groupEntity = db.Groups.FirstOrDefault(x => x.Id == group.Id.Value);
                if (groupEntity is not null) db.Groups.Remove(groupEntity);
                break;
            default:
                throw new NotSupportedException($"Unsupported room type: {aggregate.GetType().Name}");
        }

        db.SaveChanges();
    }

    public void Save(IRoom aggregate)
    {
        switch (aggregate)
        {
            case Dialogue dialogue:
            {
                DialogueEntity dialogueEntity = GetDialogueBaseScope()
                                                    .FirstOrDefault(x => x.Id == dialogue.Id.Value)
                                                ?? throw new EntityNotFoundException(typeof(Dialogue), dialogue.Id);
                dialogueMapper.ApplyToTracked(dialogue, dialogueEntity);
                break;
            }
            case Group group:
            {
                GroupEntity groupEntity = GetGroupBaseScope()
                                              .FirstOrDefault(x => x.Id == group.Id.Value)
                                          ?? throw new EntityNotFoundException(typeof(Group), group.Id);
                groupMapper.ApplyToTracked(group, groupEntity);
                break;
            }
            default:
                throw new NotSupportedException($"Unsupported room type: {aggregate.GetType().Name}");
        }

        db.SaveChanges();
    }

    public IRoom? FindRoomByGuid(Guid id)
    {
        IRoom? group = FindById(new GroupId(id));
        if (group is not null)
            return group;
        return FindById(new DialogueId(id));
    }
}