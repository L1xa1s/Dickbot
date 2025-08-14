using DickBot.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DickBot.Infrastructure;

public class UserConfiguration : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> builder)
    {
        builder.HasKey(x => new { x.Id,x.ChatId});

        builder.Property(p => p.Id)
            .IsRequired();
        builder.Property(p => p.ChatId)
            .IsRequired();
    }
}
