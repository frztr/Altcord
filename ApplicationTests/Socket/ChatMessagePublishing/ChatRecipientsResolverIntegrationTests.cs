using ApplicationLayer.Auth;
using ApplicationLayer.Chat.Services;
using Domain.Aggregates.Chat;
using Domain.Aggregates.Dialogue;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Repositories;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.Socket.ChatMessagePublishing;

public sealed class ChatRecipientsResolverIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    private IChatRepository Chats => GetService<IChatRepository>();
    private IChatRecipientsResolver Resolver => GetService<IChatRecipientsResolver>();

    [Fact]
    public async Task DialogueIncludesAllMembersWhenAuthorized()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId peerId = new(Guid.NewGuid());
        Guid dialogueId = Guid.NewGuid();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "a", Avatar = "" });
        Db.Users.Add(new UserEntity { Id = peerId, Name = "p", Avatar = "" });
        Db.Dialogues.Add(new DialogueEntity { Id = dialogueId });
        Db.Set<DialogueUserEntity>().AddRange(
            new DialogueUserEntity { UserId = actorId, DialogueId = dialogueId },
            new DialogueUserEntity { UserId = peerId, DialogueId = dialogueId });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        var chat = Chats.GetById(new DialogueId(dialogueId));
        IReadOnlyCollection<UserId> recipients =
            await Resolver.ResolveRecipients(chat, TestContext.Current.CancellationToken);
        Assert.Equal(2, recipients.Count);
        Assert.Contains(actorId, recipients);
        Assert.Contains(peerId, recipients);
    }

    [Fact]
    public async Task PublicTextChannelIncludesAllServerMembers()
    {
        UserId ownerId = new(Guid.NewGuid());
        UserId memberA = new(Guid.NewGuid());
        UserId memberB = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Guid channelId = Guid.NewGuid();
        Db.Users.AddRange(
            new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty },
            new UserEntity { Id = memberA, Name = "a", Avatar = string.Empty },
            new UserEntity { Id = memberB, Name = "b", Avatar = string.Empty });
        Db.Set<UserServerMembershipEntity>().AddRange(
            new UserServerMembershipEntity { UserId = ownerId, ServerId = serverId },
            new UserServerMembershipEntity { UserId = memberA, ServerId = serverId },
            new UserServerMembershipEntity { UserId = memberB, ServerId = serverId });
        Db.Servers.Add(new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild",
            TextChannels =
            [
                new TextChannelEntity
                {
                    Id = channelId,
                    ServerId = serverId,
                    Name = "general",
                    IsPrivate = false
                }
            ]
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        IChat chat = Chats.GetById(new TextChannelId(channelId));
        IReadOnlyCollection<UserId> recipients =
            await Resolver.ResolveRecipients(chat, TestContext.Current.CancellationToken);
        Assert.Equal(3, recipients.Count);
        Assert.Contains(ownerId, recipients);
        Assert.Contains(memberA, recipients);
        Assert.Contains(memberB, recipients);
    }

    [Fact]
    public async Task PrivateTextChannelIncludesOnlyUsersInAllowedListEvenIfOwnerMissingFromAllowed()
    {
        UserId ownerId = new(Guid.NewGuid());
        UserId allowedMemberId = new(Guid.NewGuid());
        UserId otherMemberId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Guid channelId = Guid.NewGuid();
        Db.Users.AddRange(
            new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty },
            new UserEntity { Id = allowedMemberId, Name = "allowed", Avatar = string.Empty },
            new UserEntity { Id = otherMemberId, Name = "other", Avatar = string.Empty });
        Db.Set<UserServerMembershipEntity>().AddRange(
            new UserServerMembershipEntity { UserId = ownerId, ServerId = serverId },
            new UserServerMembershipEntity { UserId = allowedMemberId, ServerId = serverId },
            new UserServerMembershipEntity { UserId = otherMemberId, ServerId = serverId });
        TextChannelEntity channel = new()
        {
            Id = channelId,
            ServerId = serverId,
            Name = "staff",
            IsPrivate = true
        };
        channel.AllowedUsers.Add(new TextChannelAllowedUserEntity
        {
            TextChannelId = channelId,
            UserId = allowedMemberId
        });
        Db.Servers.Add(new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild",
            TextChannels = [channel]
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        IChat chat = Chats.GetById(new TextChannelId(channelId));
        IReadOnlyCollection<UserId> recipients =
            await Resolver.ResolveRecipients(chat, TestContext.Current.CancellationToken);
        Assert.Equal(2, recipients.Count);
        Assert.Contains(allowedMemberId, recipients);
        Assert.Contains(ownerId, recipients);
        Assert.DoesNotContain(otherMemberId, recipients);
    }
}