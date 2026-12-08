using BookStoreApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStoreApp.Data.Configurations
{
    //(Cart و CartItem و Order و OrderItem و Payment)

    public class CartConfigurations : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> b)
        {
            b.HasKey(c => c.Id);
            b.Property(c => c.CouponCode).HasMaxLength(50);
            b.HasIndex(c => c.UserId).IsUnique();
            b.HasOne<AppUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);

            b.HasMany(c => c.Items).WithOne().HasForeignKey(ci => ci.CartId).OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class CartItemConfigurations : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> b)
        {
            b.HasKey(ci => ci.Id);
            b.ToTable(t => t.HasCheckConstraint("CK_CartItem_Quantity", "Quantity > 0"));
            b.HasIndex(t => new { t.CartId, t.BookId }).IsUnique();
            b.HasOne(ci => ci.Book).WithMany().HasForeignKey(ci => ci.BookId).OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class OrderConfigurations : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> b)
        {
            b.HasKey(o => o.Id);
            b.Property(o => o.Status).IsRequired();
            b.Property(o => o.Status).HasConversion<string>().HasMaxLength(30);
            b.Property(o => o.CouponCode).HasMaxLength(50);

            b.Property(o => o.Total).IsRequired().HasPrecision(18, 2);
            b.Property(o => o.Subtotal).IsRequired().HasPrecision(18, 2);
            b.Property(o => o.DiscountAmount).IsRequired().HasPrecision(18, 2);
            b.Property(o => o.ShippingCost).IsRequired().HasPrecision(18, 2);
            b.Property(o => o.Tax).IsRequired().HasPrecision(18, 2);

            b.HasIndex(o => o.OrderNumber).IsUnique();
            b.HasIndex(x => new { x.UserId, x.Status });
        
            b.HasMany(o => o.Items).WithOne().HasForeignKey(oi => oi.OrderId);
            b.HasOne(o => o.User).WithMany().HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(o => o.Payment).WithOne()
             .HasForeignKey<Payment>(p => p.OrderId).OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class  OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> b)
        {
            b.Property(oi => oi.UnitPrice).HasPrecision(18, 2);
            b.HasOne(oi => oi.Book).WithMany().HasForeignKey(oi => oi.BookId).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> b)
        {
            b.Property(p => p.Method).IsRequired().HasMaxLength(50);
            b.Property(p => p.Status).HasConversion<string>().HasMaxLength(30);
            b.Property(p => p.TransactionId).HasMaxLength(100);
        }
    }

}


