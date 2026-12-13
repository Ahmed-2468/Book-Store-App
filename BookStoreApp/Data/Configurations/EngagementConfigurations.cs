using BookStoreApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStoreApp.Data.Configurations
{
    //(Review و FlashSale و Coupon و Wishlist)
    public class ReviewConfigurations : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> b)
        {
            b.ToTable(b => b.HasCheckConstraint("CK_Review_Rating", "[Rating] >= 1 AND [Rating] <= 5"));
            b.Property(r => r.Comment).HasMaxLength(1000);
            b.HasIndex(r => new { r.UserId, r.BookId }).IsUnique();
        
            b.HasOne(r => r.Book).WithMany(b => b.Reviews).HasForeignKey(r => r.BookId);
            b.HasOne(r => r.User).WithMany().HasForeignKey(r => r.UserId);
        }
    }

    public class FlashSaleConfigurations : IEntityTypeConfiguration<FlashSale>
    {
        public void Configure(EntityTypeBuilder<FlashSale> b)
        {
            b.Property(f => f.SalePrice).HasPrecision(18, 2);
            b.HasIndex(f => new {f.StartAt, f.EndAt}).IsUnique();
            b.HasOne(f => f.Book).WithMany().HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class CouponConfigurations : IEntityTypeConfiguration<Coupon>
    {
        public void Configure(EntityTypeBuilder<Coupon> b)
        {
            b.Property(c => c.DiscountPercentage).HasPrecision(5, 2);
            b.Property(x => x.Code).HasMaxLength(30).IsRequired();
            b.HasIndex(c => c.Code).IsUnique();
        }
    }

    public class WishlistConfigurations : IEntityTypeConfiguration<WishlistItem>
    {
        public void Configure(EntityTypeBuilder<WishlistItem> b)
        {
            b.HasKey(w => new { w.UserId, w.BookId });
            b.HasOne(w => w.Book).WithMany().HasForeignKey(w => w.BookId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne<AppUser>().WithMany().HasForeignKey(w => w.UserId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
