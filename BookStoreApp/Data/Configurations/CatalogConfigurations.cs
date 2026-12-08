using BookStoreApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStoreApp.Data.Configurations
{
    //(Category و Publisher و Book و BookTranslation)
    public class CategoryConfigurations : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.NameEn).IsRequired().HasMaxLength(100);
            builder.Property(c => c.NameAr).IsRequired().HasMaxLength(100);
            builder.HasMany(c => c.Books).WithOne(b => b.Category).HasForeignKey(b => b.CategoryId);
        }
    }

    public class PublisherConfigurations : IEntityTypeConfiguration<Publisher>
    {
        public void Configure(EntityTypeBuilder<Publisher> builder)
        {
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
            builder.HasIndex(p => p.Name).IsUnique();
        }
    }

    public class BookConfigurations : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasKey(b => b.Id);
            builder.Property(x => x.Asin).HasMaxLength(20).IsRequired();
            builder.Property(b => b.Price).IsRequired().HasPrecision(18, 2);
            builder.Property(b => b.Stock).IsRequired();
            builder.Property(b => b.ImageUrl).IsRequired().HasMaxLength(500);
            builder.Property(b => b.DiscountCode).HasMaxLength(50);
            builder.Property(b => b.DiscountPercent).HasPrecision(5, 2);
            builder.Property(b => b.Stock).IsRequired();

            builder.HasIndex(b => b.Asin).IsUnique();
            builder.HasIndex(b => b.Year);
            builder.HasIndex(b => b.IsBestSeller);

            builder.HasOne(b => b.Category).WithMany(c => c.Books).HasForeignKey(x => x.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Publisher).WithMany(p => p.Books).HasForeignKey(x => x.PublisherId)
                  .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(b => b.Translations).WithOne().HasForeignKey(t => t.BookId)
                  .OnDelete(DeleteBehavior.Cascade);

        }
    }

    public class BookTranslationConfigurations : IEntityTypeConfiguration<BookTranslation>
    {
        public void Configure(EntityTypeBuilder<BookTranslation> builder)
        {
            builder.Property(t => t.Lang).IsRequired().HasMaxLength(5);
            builder.Property(t => t.Title).IsRequired().HasMaxLength(250);
            builder.Property(t => t.Description).IsRequired().HasMaxLength(2000);

            builder.HasIndex(x => new { x.BookId, x.Lang }).IsUnique(); // to ensure that each book has only one translation per language
        }
    }
}
