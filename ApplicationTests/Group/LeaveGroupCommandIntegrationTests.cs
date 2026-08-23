using ApplicationLayer.Auth;
using ApplicationLayer.Group.Create;
using ApplicationLayer.Group.Leave;
using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;
using Testing.Fixtures;

namespace ApplicationTests.Group;

public sealed class LeaveGroupCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    [Fact]
    public async Task MediatorRemovesActorFromGroupWhenOthersRemain()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId memberA = new(Guid.NewGuid());
        UserId memberB = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = memberA, Name = "a", Avatar = string.Empty },
            new UserEntity { Id = memberB, Name = "b", Avatar = string.Empty });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<CreateGroupResultDto> createResult = await Mediator.Send(
            new CreateGroupCommand([memberA.Value, memberB.Value]),
            TestContext.Current.CancellationToken);
        Assert.True(createResult.IsSuccess);
        Guid groupId = createResult.Value.GroupId;
        Result leaveResult = await Mediator.Send(
            new LeaveGroupCommand(groupId),
            TestContext.Current.CancellationToken);
        Assert.True(leaveResult.IsSuccess);
        List<UserId> memberIds = await Db.Set<GroupUserEntity>()
            .Where(x => x.GroupId == groupId)
            .Select(x => x.UserId)
            .ToListAsync(TestContext.Current.CancellationToken);
        Assert.Equal(2, memberIds.Count);
        Assert.DoesNotContain(actorId, memberIds);
        Assert.Contains(memberA, memberIds);
        Assert.Contains(memberB, memberIds);
    }

    [Fact]
    public async Task MediatorReturnsFailureWhenActorNotInGroup()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId memberA = new(Guid.NewGuid());
        UserId memberB = new(Guid.NewGuid());
        Guid groupId = Guid.NewGuid();
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = memberA, Name = "a", Avatar = string.Empty },
            new UserEntity { Id = memberB, Name = "b", Avatar = string.Empty });
        Db.Groups.Add(new GroupEntity
        {
            Id = groupId,
            ActiveCallId = null,
            Users =
            [
                new GroupUserEntity { GroupId = groupId, UserId = memberA },
                new GroupUserEntity { GroupId = groupId, UserId = memberB }
            ]
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result leaveResult = await Mediator.Send(
            new LeaveGroupCommand(groupId),
            TestContext.Current.CancellationToken);
        Assert.True(leaveResult.IsFailure);
        Assert.Equal("Пользователь не находится в данной группе.", leaveResult.Error);
    }

    [Fact]
    public async Task MediatorDeletesGroupWhenActorWasLastMember()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        Guid groupId = Guid.NewGuid();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        Db.Groups.Add(new GroupEntity
        {
            Id = groupId,
            ActiveCallId = null,
            Users = [new GroupUserEntity { GroupId = groupId, UserId = actorId }]
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result leaveResult = await Mediator.Send(
            new LeaveGroupCommand(groupId),
            TestContext.Current.CancellationToken);
        Assert.True(leaveResult.IsSuccess);
        GroupEntity? persisted = await Db.Groups
            .FirstOrDefaultAsync(x => x.Id == groupId, TestContext.Current.CancellationToken);
        Assert.Null(persisted);
    }

    [Fact]
    public async Task MediatorThrowsWhenGroupDoesNotExist()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Guid missingGroupId = Guid.NewGuid();
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Mediator.Send(
            new LeaveGroupCommand(missingGroupId),
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task MediatorLeavesActiveCallAndClearsGroupActiveCallWhenActorLeavesAndTwoCallClientsRemain()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId memberId = new(Guid.NewGuid());
        Guid groupId = Guid.NewGuid();
        CallId callId = new(Guid.NewGuid());
        ClientId actorClientId = new(Guid.NewGuid());
        ClientId memberClientId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = memberId, Name = "member", Avatar = string.Empty });
        Db.Groups.Add(new GroupEntity
        {
            Id = groupId,
            ActiveCallId = callId,
            Users =
            [
                new GroupUserEntity { GroupId = groupId, UserId = actorId },
                new GroupUserEntity { GroupId = groupId, UserId = memberId }
            ]
        });
        Db.Calls.Add(new CallEntity
        {
            Id = callId,
            Status = CallStatus.Active,
            DateTimeBegan = DateTime.UtcNow,
            DateTimeEnd = null,
            RoomRef = new RoomRefEntity
            {
                RoomId = groupId,
                RoomKind = RoomKindEntity.Group
            }
        });
        Db.Clients.AddRange(
            new ClientEntity
            {
                Id = actorClientId,
                UserId = actorId,
                CurrentVoiceChatKind = VoiceChatKindEntity.Call,
                CurrentVoiceChatId = callId.Value
            },
            new ClientEntity
            {
                Id = memberClientId,
                UserId = memberId,
                CurrentVoiceChatKind = VoiceChatKindEntity.Call,
                CurrentVoiceChatId = callId.Value
            });
        Db.Set<CallClientEntity>().AddRange(
            new CallClientEntity { CallId = callId, ClientId = actorClientId.Value, UserId = actorId.Value },
            new CallClientEntity { CallId = callId, ClientId = memberClientId.Value, UserId = memberId.Value });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result leaveResult = await Mediator.Send(
            new LeaveGroupCommand(groupId),
            TestContext.Current.CancellationToken);
        Assert.True(leaveResult.IsSuccess);
        GroupEntity? group = await Db.Groups
            .Include(x => x.Users)
            .FirstOrDefaultAsync(x => x.Id == groupId, TestContext.Current.CancellationToken);
        Assert.NotNull(group);
        Assert.Null(group!.ActiveCallId);
        Assert.Single(group.Users);
        Assert.Equal(memberId, group.Users.Single().UserId);
        CallEntity? call = await Db.Calls
            .FirstOrDefaultAsync(x => x.Id == callId, TestContext.Current.CancellationToken);
        Assert.NotNull(call);
        Assert.Equal(CallStatus.Ended, call!.Status);
        Assert.NotNull(call.DateTimeEnd);
        ClientEntity? actorClient = await Db.Clients
            .FirstAsync(x => x.Id == actorClientId, TestContext.Current.CancellationToken);
        ClientEntity? memberClient = await Db.Clients
            .FirstAsync(x => x.Id == memberClientId, TestContext.Current.CancellationToken);
        Assert.Equal(VoiceChatKindEntity.None, actorClient.CurrentVoiceChatKind);
        Assert.Null(actorClient.CurrentVoiceChatId);
        Assert.Equal(VoiceChatKindEntity.None, memberClient.CurrentVoiceChatKind);
        Assert.Null(memberClient.CurrentVoiceChatId);
    }

    [Fact]
    public async Task MediatorLeavesActiveCallButKeepsCallActiveWhenMoreThanTwoClientsRemain()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId memberA = new(Guid.NewGuid());
        UserId memberB = new(Guid.NewGuid());

        Guid groupId = Guid.NewGuid();
        CallId callId = new(Guid.NewGuid());

        ClientId actorClientId = new(Guid.NewGuid());
        ClientId memberAClientId = new(Guid.NewGuid());
        ClientId memberBClientId = new(Guid.NewGuid());

        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = memberA, Name = "a", Avatar = string.Empty },
            new UserEntity { Id = memberB, Name = "b", Avatar = string.Empty });

        Db.Groups.Add(new GroupEntity
        {
            Id = groupId,
            ActiveCallId = callId,
            Users =
            [
                new GroupUserEntity { GroupId = groupId, UserId = actorId },
                new GroupUserEntity { GroupId = groupId, UserId = memberA },
                new GroupUserEntity { GroupId = groupId, UserId = memberB }
            ]
        });

        Db.Calls.Add(new CallEntity
        {
            Id = callId,
            Status = CallStatus.Active,
            DateTimeBegan = DateTime.UtcNow,
            DateTimeEnd = null,
            RoomRef = new RoomRefEntity
            {
                RoomId = groupId,
                RoomKind = RoomKindEntity.Group
            }
        });

        Db.Clients.AddRange(
            new ClientEntity
            {
                Id = actorClientId, UserId = actorId, CurrentVoiceChatKind = VoiceChatKindEntity.Call,
                CurrentVoiceChatId = callId.Value
            },
            new ClientEntity
            {
                Id = memberAClientId, UserId = memberA, CurrentVoiceChatKind = VoiceChatKindEntity.Call,
                CurrentVoiceChatId = callId.Value
            },
            new ClientEntity
            {
                Id = memberBClientId, UserId = memberB, CurrentVoiceChatKind = VoiceChatKindEntity.Call,
                CurrentVoiceChatId = callId.Value
            });

        Db.Set<CallClientEntity>().AddRange(
            new CallClientEntity { CallId = callId, ClientId = actorClientId.Value, UserId = actorId.Value },
            new CallClientEntity { CallId = callId, ClientId = memberAClientId.Value, UserId = memberA.Value },
            new CallClientEntity { CallId = callId, ClientId = memberBClientId.Value, UserId = memberB.Value });

        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();

        Result leaveResult = await Mediator.Send(
            new LeaveGroupCommand(groupId),
            TestContext.Current.CancellationToken);

        Assert.True(leaveResult.IsSuccess);

        GroupEntity? group = await Db.Groups
            .Include(x => x.Users)
            .FirstOrDefaultAsync(x => x.Id == groupId, TestContext.Current.CancellationToken);

        Assert.NotNull(group);
        Assert.Equal(callId, group!.ActiveCallId);
        Assert.Equal(2, group.Users.Count);
        Assert.DoesNotContain(group.Users, u => Equals(u.UserId, actorId));

        CallEntity? call = await Db.Calls
            .FirstOrDefaultAsync(x => x.Id == callId, TestContext.Current.CancellationToken);

        Assert.NotNull(call);
        Assert.Equal(CallStatus.Active, call!.Status);
        Assert.Null(call.DateTimeEnd);

        ClientEntity actorClient =
            await Db.Clients.FirstAsync(x => x.Id == actorClientId, TestContext.Current.CancellationToken);
        Assert.Equal(VoiceChatKindEntity.None, actorClient.CurrentVoiceChatKind);
        Assert.Null(actorClient.CurrentVoiceChatId);
    }
}