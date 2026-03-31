using Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

internal static class BuilderRefsExtensions
{
    public static void ConfigureOwnedRefs(this ModelBuilder mb)
    {
        mb.Entity<MessageEntity>(b =>
        {
            b.OwnsOne(x => x.ChatRef, owned =>
            {
                owned.Property(p => p.ChatId).HasColumnName("chat_id").IsRequired();
                owned.Property(p => p.ChatKind).HasColumnName("chat_kind").HasConversion<int>().IsRequired();
            });
        });
        mb.Entity<CallEntity>(b =>
        {
            b.OwnsOne(x => x.RoomRef, owned =>
            {
                owned.Property(p => p.RoomId).HasColumnName("room_id").IsRequired();
                owned.Property(p => p.RoomKind).HasColumnName("room_kind").HasConversion<int>().IsRequired();
            });
        });
    }
}