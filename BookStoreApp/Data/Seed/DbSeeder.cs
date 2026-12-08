using BookStoreApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace BookStoreApp.Data.Seed
{
    public class DbSeeder
    {
        public  static async Task SeedAsync(IServiceProvider sp)
        {
            var db = sp.GetRequiredService<AppDbContext>();
            var config = sp.GetRequiredService<IConfiguration>();

            await db.Database.MigrateAsync(); // Apply any pending migrations to the database

            await SeedRolesAndAdminAsync(sp, config);
            await SeedCatalogAsync(db);
        }

        public static async Task SeedRolesAndAdminAsync(IServiceProvider sp, IConfiguration config)
        {
            var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = sp.GetRequiredService<UserManager<AppUser>>();

            foreach (var role in new[] { "Admin", "User" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var Email = config["SeedAdmin:Email"]!;
            if (await userManager.FindByEmailAsync(Email) != null) return;

            var admin = new AppUser
            {
                UserName = Email,
                Email = Email,
                FirstName = "Admin",
                LastName = "Book Store",
                EmailConfirmed = true
            };

            IdentityResult result = await userManager.CreateAsync(admin, config["SeedAdmin:Password"]!);
            if (!result.Succeeded)
            {
                throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
            }
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        private static async Task SeedCatalogAsync(AppDbContext db)
        {
            if (await db.Categories.AnyAsync()) return;

            var categories = new List<Category>
        {
            new() { NameEn = "Business",  NameAr = "أعمال" },
            new() { NameEn = "Self Help", NameAr = "تطوير الذات" },
            new() { NameEn = "History",   NameAr = "تاريخ" },
            new() { NameEn = "Romance",   NameAr = "رومانسي" },
            new() { NameEn = "Fantasy",   NameAr = "خيال" },
            new() { NameEn = "Art",       NameAr = "فن" },
            new() { NameEn = "Kids",      NameAr = "أطفال" },
            new() { NameEn = "Music",     NameAr = "موسيقى" },
            new() { NameEn = "Cooking",   NameAr = "طبخ" },
        };

            var publishers = new List<Publisher>
        {
            new() { Name = "Plata Publishing" },
            new() { Name = "Penguin Books" },
            new() { Name = "HarperCollins" },
        };

            db.Categories.AddRange(categories);
            db.Publishers.AddRange(publishers);
            await db.SaveChangesAsync();

            var business = categories.First(c => c.NameEn == "Business");
            var selfHelp = categories.First(c => c.NameEn == "Self Help");
            var history = categories.First(c => c.NameEn == "History");

            var books = new List<Book>
        {
             NewBook("B09TWSRMCB", "Robert T. Kiyosaki", 1999, 40m, "images/book-8.png", business, publishers[0],
                    "Rich Dad Poor Dad", "أبي الغني وأبي الفقير",
                    "What the rich teach their kids about money.", "ما يعلّمه الأغنياء لأبنائهم عن المال.",
                    bestSeller: true, discount: 25m, discountCode: "Ne212", rating: 4.5, reviews: 210),

            NewBook("B07D23CFGR", "James Clear", 2018, 35m, "images/book-1.jpg", selfHelp, publishers[1],
                    "Atomic Habits", "العادات الذرية",
                    "An easy way to build good habits.", "طريقة سهلة لبناء عادات جيدة.",
                    bestSeller: true, rating: 4.8, reviews: 320),

            NewBook("B00INIYG3C", "Yuval Noah Harari", 2011, 45m, "images/book-1.jpg", history, publishers[2],
                    "Sapiens", "العاقل",
                    "A brief history of humankind.", "تاريخ موجز للبشرية.",
                    rating: 4.6, reviews: 180),
        };
            db.Books.AddRange(books);

            db.Coupons.Add(new Coupon
            {
                Code = "WELCOME10",
                DiscountPercentage = 10,
                ExpiresAt = DateTime.UtcNow.AddMonths(6),
                MaxUses = 1000
            });
            await db.SaveChangesAsync();

            db.FlashSales.Add(new FlashSale
            {
                BookId = books[0].Id,
                SalePrice = 30m,
                StockLimit = 10,
                Sold = 6,                                     // books left"
                StartAt = DateTime.UtcNow,
                EndAt = DateTime.UtcNow.AddDays(2)
            });
            await db.SaveChangesAsync();
        }

        private static Book NewBook(
        string asin, string author, int year, decimal price, string image,
        Category category, Publisher publisher,
        string titleEn, string titleAr, string descEn, string descAr,
        bool bestSeller = false, decimal discount = 0, string? discountCode = null,
        double rating = 0, int reviews = 0) => new()
        {
            Asin = asin,
            Author = author,
            Year = year,
            Price = price,
            ImageUrl = image,
            Stock = 50,
            FreeShipping = true,
            IsBestSeller = bestSeller,
            DiscountPercent = discount,
            DiscountCode = discountCode,
            RatingAverage = rating,
            ReviewsCount = reviews,
            Category = category,
            Publisher = publisher,
            Translations =
        {
            new BookTranslation { Lang = "en", Title = titleEn, Description = descEn },
            new BookTranslation { Lang = "ar", Title = titleAr, Description = descAr },
        }

        };
    }

}
