using BookStoreApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStoreApp.Data.Configurations
{
    //(RefreshToken , PasswordResetCode , ContactMessage)
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> b)
        {
            b.Property(r => r.Token).IsRequired();
            b.HasIndex(r => r.Token).IsUnique();
            b.HasOne<AppUser>().WithMany().HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class PasswordResetCodeConfiguration : IEntityTypeConfiguration<PasswordResetCode>
    {
        public void Configure(EntityTypeBuilder<PasswordResetCode> b)
        {
            b.Property(p => p.CodeHash).IsRequired();
            b.HasOne<AppUser>().WithMany().HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
    {
        public void Configure(EntityTypeBuilder<ContactMessage> b)
        {
            b.Property(c => c.Email).IsRequired().HasMaxLength(100);
            b.Property(c => c.Name).IsRequired().HasMaxLength(200);
            b.Property(c => c.Message).IsRequired().HasMaxLength(2000);
        }
    }
}
