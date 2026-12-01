using Microsoft.EntityFrameworkCore;
using SubscriptionManager.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SubscriptionManager.Infrastructure.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(s => s.Id);
        builder.Property(user => user.Email).IsRequired().HasMaxLength(320);
        builder.Property(user => user.PasswordHash).IsRequired().HasMaxLength(512);
        builder.Property(user => user.RefreshTokenHash).HasMaxLength(64);
        builder.HasIndex(s => s.Email).IsUnique();
        builder.HasIndex(user => user.RefreshTokenHash)
            .IsUnique()
            .HasFilter("[RefreshTokenHash] IS NOT NULL");
        builder.HasMany(s => s.Subscriptions).WithOne(s => s.User).HasForeignKey(s => s.UserId);
    }
}
