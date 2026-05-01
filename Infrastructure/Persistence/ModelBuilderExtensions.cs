using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.InviteLink;
using Domain.Aggregates.Message;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Entities;
using Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastructure.Persistence;

internal static class ModelBuilderExtensions
{
    private static ValueConverter<TId, Guid> IdConverter<TId>(Func<Guid, TId> factory)
        where TId : AbstractIdentity<Guid>
        => new(v => v.Value, v => factory(v));

    internal static void ConfigureUser(this ModelBuilder mb)
    {
        var user = mb.Entity<UserEntity>();
        user.ToTable("users");
        user.HasKey(x => x.Id);
        user.Property(x => x.Id).HasConversion(IdConverter(g => new UserId(g))).ValueGeneratedNever();
        user.Property(x => x.Name).HasMaxLength(128).IsRequired();
        user.Property(x => x.Avatar).HasMaxLength(1024).IsRequired();

        var friend = mb.Entity<UserFriendEntity>();
        friend.ToTable("user_friends");
        friend.HasKey(x => new { x.UserId, x.FriendUserId });
        friend.Property(x => x.UserId).HasConversion(IdConverter(g => new UserId(g))).IsRequired();
        friend.Property(x => x.FriendUserId).HasConversion(IdConverter(g => new UserId(g))).IsRequired();

        friend.HasOne<UserEntity>()
            .WithMany(u => u.Friends)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        friend.HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(x => x.FriendUserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        var req = mb.Entity<UserFriendRequestEntity>();
        req.ToTable("user_friend_requests");
        req.HasKey(x => new { x.UserId, x.OtherUserId, x.Direction });
        req.Property(x => x.UserId).HasConversion(IdConverter(g => new UserId(g)));
        req.Property(x => x.OtherUserId).HasConversion(IdConverter(g => new UserId(g)));

        req.HasOne<UserEntity>()
            .WithMany(u => u.FriendRequests)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        req.HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(x => x.OtherUserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        var membership = mb.Entity<UserServerMembershipEntity>();
        membership.ToTable("user_server_memberships");
        membership.HasKey(x => new { x.UserId, x.ServerId });
        membership.Property(x => x.UserId).HasConversion(IdConverter(g => new UserId(g)));
        membership.Property(x => x.ServerId).HasConversion(IdConverter(g => new ServerId(g)));
        membership.HasIndex(x => new { x.ServerId, x.UserId });
        membership.HasOne<UserEntity>()
            .WithMany(u => u.Servers)
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }

    internal static void ConfigureServer(this ModelBuilder mb)
    {
        var server = mb.Entity<ServerEntity>();
        server.ToTable("servers");
        server.HasKey(x => x.Id);
        server.Property(x => x.Id).HasConversion(IdConverter(g => new ServerId(g))).ValueGeneratedNever();
        server.Property(x => x.OwnerUserId).HasConversion(IdConverter(g => new UserId(g)));
        server.Property(x => x.Name).HasMaxLength(128).IsRequired();
        server.HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(x => x.OwnerUserId)
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired();
    }

    internal static void ConfigureChannel(this ModelBuilder mb)
    {
        var text = mb.Entity<TextChannelEntity>();
        text.ToTable("text_channels");
        text.HasKey(x => x.Id);
        text.Property(x => x.ServerId).HasConversion(IdConverter(g => new ServerId(g)));
        text.Property(x => x.Name).HasMaxLength(128).IsRequired();

        text.HasOne(x => x.Server)
            .WithMany(x => x.TextChannels)
            .HasForeignKey(x => x.ServerId)
            .OnDelete(DeleteBehavior.Cascade);

        var voice = mb.Entity<VoiceChannelEntity>();
        voice.ToTable("voice_channels");
        voice.HasKey(x => x.Id);
        voice.Property(x => x.ServerId).HasConversion(IdConverter(g => new ServerId(g)));
        voice.Property(x => x.Name).HasMaxLength(128).IsRequired();
        voice.HasOne(x => x.Server)
            .WithMany(x => x.VoiceChannels)
            .HasForeignKey(x => x.ServerId)
            .OnDelete(DeleteBehavior.Cascade);

        var tAllowed = mb.Entity<TextChannelAllowedUserEntity>();
        tAllowed.ToTable("text_channel_allowed_users");
        tAllowed.HasKey(x => new { x.TextChannelId, x.UserId });
        tAllowed.Property(x => x.UserId).HasConversion(IdConverter(g => new UserId(g)));
        tAllowed.HasOne(x => x.TextChannel)
            .WithMany(x => x.AllowedUsers)
            .HasForeignKey(x => x.TextChannelId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        tAllowed.HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        var vAllowed = mb.Entity<VoiceChannelAllowedUserEntity>();
        vAllowed.ToTable("voice_channel_allowed_users");
        vAllowed.HasKey(x => new { x.VoiceChannelId, x.UserId });
        vAllowed.Property(x => x.UserId).HasConversion(IdConverter(g => new UserId(g)));
        vAllowed.HasOne(x => x.VoiceChannel)
            .WithMany(x => x.AllowedUsers)
            .HasForeignKey(x => x.VoiceChannelId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        vAllowed.HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        var vClients = mb.Entity<VoiceChannelClientEntity>();
        vClients.ToTable("voice_channel_clients");
        vClients.HasKey(x => new { x.VoiceChannelId, x.ClientId });
        vClients.HasIndex(x => x.ClientId).IsUnique();
        vClients.HasOne(x => x.VoiceChannel)
            .WithMany(x => x.ActiveClients)
            .HasForeignKey(x => x.VoiceChannelId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        vClients.HasOne(x => x.Client)
            .WithMany()
            .HasForeignKey(x => x.ClientId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }

    internal static void ConfigureClient(this ModelBuilder mb)
    {
        var client = mb.Entity<ClientEntity>();
        client.ToTable("clients");
        client.HasKey(x => x.Id);
        client.Property(x => x.Id).HasConversion(IdConverter(g => new ClientId(g))).ValueGeneratedNever();
        client.Property(x => x.UserId).HasConversion(IdConverter(g => new UserId(g)));
        client.HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }

    internal static void ConfigureRoom(this ModelBuilder mb)
    {
        var dialogue = mb.Entity<DialogueEntity>();
        dialogue.ToTable("dialogues");
        dialogue.HasKey(x => x.Id);
        dialogue.Property(x => x.ActiveCallId)
            .HasConversion(
                v => v == null ? (Guid?)null : v.Value,
                v => v == null ? null : new CallId(v.Value));
        var group = mb.Entity<GroupEntity>();
        group.ToTable("groups");
        group.HasKey(x => x.Id);
        group.Property(x => x.ActiveCallId)
            .HasConversion(
                v => v == null ? (Guid?)null : v.Value,
                v => v == null ? null : new CallId(v.Value));
        var dialogueUser = mb.Entity<DialogueUserEntity>();
        dialogueUser.ToTable("dialogue_users");
        dialogueUser.HasKey(x => new { x.DialogueId, x.UserId });
        dialogueUser.Property(x => x.UserId).HasConversion(IdConverter(g => new UserId(g)));
        dialogueUser.HasOne(x => x.Dialogue)
            .WithMany(x => x.Users)
            .HasForeignKey(x => x.DialogueId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        dialogueUser.HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        var groupUser = mb.Entity<GroupUserEntity>();
        groupUser.ToTable("group_users");
        groupUser.HasKey(x => new { x.GroupId, x.UserId });
        groupUser.Property(x => x.UserId).HasConversion(IdConverter(g => new UserId(g)));
        groupUser.HasOne(x => x.Group)
            .WithMany(x => x.Users)
            .HasForeignKey(x => x.GroupId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        groupUser.HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }

    internal static void ConfigureCall(this ModelBuilder mb)
    {
        var call = mb.Entity<CallEntity>();
        call.ToTable("calls");
        call.HasKey(x => x.Id);
        call.Property(x => x.Id).HasConversion(IdConverter(g => new CallId(g))).ValueGeneratedNever();
        call.Property(x => x.Status).HasConversion<int>();
        var callClient = mb.Entity<CallClientEntity>();
        callClient.ToTable("call_clients");
        callClient.HasKey(x => new { x.CallId, x.ClientId });
        callClient.Property(x => x.CallId)
            .HasConversion(IdConverter(g => new CallId(g)));
        callClient.HasOne<CallEntity>()
            .WithMany(x => x.Clients)
            .HasForeignKey(x => x.CallId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }

    internal static void ConfigureMessage(this ModelBuilder mb)
    {
        var message = mb.Entity<MessageEntity>();
        message.ToTable("messages");
        message.HasKey(x => x.Id);
        message.Property(x => x.Id).HasConversion(IdConverter(g => new MessageId(g))).ValueGeneratedNever();
        message.Property(x => x.FromUserId).HasConversion(IdConverter(g => new UserId(g)));
        message.Property(x => x.Kind).HasConversion<int>();
        message.Property(x => x.Text).HasMaxLength(1000);
        message.HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(x => x.FromUserId)
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired();
        var attachment = mb.Entity<MessageAttachmentEntity>();
        attachment.ToTable("message_attachments");
        attachment.HasKey(x => x.Id);
        attachment.Property(x => x.MessageId).HasConversion(IdConverter(g => new MessageId(g)));
        attachment.Property(x => x.Type).HasConversion<int>();
        attachment.Property(x => x.Src).HasMaxLength(2048).IsRequired();

        attachment.HasOne<MessageEntity>()
            .WithMany(x => x.Attachments)
            .HasForeignKey(x => x.MessageId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }

    internal static void ConfigureInviteLink(this ModelBuilder mb)
    {
        var invite = mb.Entity<InviteLinkEntity>();
        invite.ToTable("invite_links");
        invite.HasKey(x => x.Id);
        invite.Property(x => x.Id).HasConversion(IdConverter(g => new InviteLinkId(g))).ValueGeneratedNever();
        invite.Property(x => x.ServerId).HasConversion(IdConverter(g => new ServerId(g)));
        invite.HasOne<ServerEntity>()
            .WithMany()
            .HasForeignKey(x => x.ServerId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }

    internal static void ConfigureAuth(this ModelBuilder mb)
    {
        var credentials = mb.Entity<UserCredentialsEntity>();
        credentials.ToTable("user_credentials");
        credentials.HasKey(x => x.UserId);
        credentials.Property(x => x.UserId)
            .HasConversion(IdConverter(g => new UserId(g)))
            .ValueGeneratedNever();
        credentials.Property(x => x.Login)
            .HasMaxLength(128)
            .IsRequired();
        credentials.HasIndex(x => x.Login).IsUnique();
        credentials.Property(x => x.PasswordHash)
            .HasMaxLength(512)
            .IsRequired();
        credentials.HasOne(x => x.User)
            .WithOne()
            .HasForeignKey<UserCredentialsEntity>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}