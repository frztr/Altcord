using ApplicationLayer.Auth;
using ApplicationLayer.DTO;
using Domain;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Events.Group;
using Domain.Repositories;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Group.Create;

public sealed class CreateGroupCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IRoomRepository roomRepository,
    IDomainEventSink domainEventSink
) : IRequestHandler<CreateGroupCommand, Result<CreateGroupResultDto>>
{
    public Task<Result<CreateGroupResultDto>> Handle(CreateGroupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        User actor = userRepository.GetById(currentUser.GetRequiredUserId());
        List<UserId> memberIds = request.UserIds
            .Distinct()
            .Select(x => new UserId(x))
            .ToList();
        if (!memberIds.Contains(actor.Id))
            memberIds.Add(actor.Id);
        if (memberIds.Count < 2)
            return Task.FromResult(
                Result<CreateGroupResultDto>.Failure("Группа должна содержать как минимум 2 участников."));
        List<User> members = userRepository.GetAllById(memberIds).ToList();
        if (members.Count != memberIds.Count)
            return Task.FromResult(
                Result<CreateGroupResultDto>.Failure("Один или несколько пользователей не найдены."));
        Result<Domain.Aggregates.Group.Group> createResult = Domain.Aggregates.Group.Group.Create(
            roomRepository.GetNextGroupId(),
            memberIds,
            activeCall: null);
        if (createResult.IsFailure)
            return Task.FromResult(Result<CreateGroupResultDto>.Failure(createResult.Error));
        Domain.Aggregates.Group.Group group = createResult.Value;
        roomRepository.Add(group);
        domainEventSink.Enqueue(new GroupCreatedEvent(
            group.Id,
            actor.Id,
            memberIds));
        return Task.FromResult(Result<CreateGroupResultDto>.Success(
            new CreateGroupResultDto(
                group.Id.Value,
                members.Select(member => new SimpleUserDto(member.Id.Value, member.Name)).ToList()
            )));
    }
}