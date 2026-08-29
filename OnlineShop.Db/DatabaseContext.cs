using Microsoft.EntityFrameworkCore;
using OnlineShop.Db.Models;

namespace OnlineShop.Db
{
    public class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Basket> Baskets { get; set; }
        public DbSet<UserFavourite> UserFavourites { get; set; }
        public DbSet<UserComparison> UserComparisons { get; set; }
        public DbSet<Order> Orders { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // По умолчанию decimal(18,2) так как VS ругался
            modelBuilder.Entity<Book>()
                .Property(x => x.Cost)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Order>()
                .Property(x => x.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<OrderItem>()
                .Property(x => x.Price)
                .HasColumnType("decimal(18,2)");

            // По умолчанию книги
            modelBuilder.Entity<Book>().HasData(new List<Book>()
            {
                new()
                {
                    Id = 1,
                    Name = "Идиот",
                    Author= "Фёдор Михайлович Достоевский",
                    NumberOfPages = 624,
                    Cost = 100,
                    Description = "«Идиот» — роман писателя Фёдора Михайловича Достоевского.",
                    Genre = Enums.Genres.novel,
                    Cover = Enums.CoverType.hardcover_frenchBinding,
                    PhotoPath = "/img/noPicture.png"
                },

                new()
                {
                    Id = 2,
                    Name = "Маленький принц",
                    Author= "Антуан де Сент-Экзюпери",
                    NumberOfPages = 224,
                    Cost = 200,
                    Description = "«Маленький принц» (фр. Le Petit Prince) — аллегорическая повесть-сказка Антуана де Сент-Экзюпери.",
                    Genre = Enums.Genres.poetry,
                    Cover = Enums.CoverType.hardcover_FullLeatherBinding,
                    PhotoPath = "/img/noPicture.png"
                },

                new()
                {
                    Id = 3,
                    Name = "Мастер и Маргарита",
                    Author= "Михаил Афанасьевич Булгаков",
                    NumberOfPages = 528,
                    Cost = 300,
                    Description = "«Мастер и Маргарита» — роман Михаила Афанасьевича Булгакова.",
                    Genre = Enums.Genres.novel,
                    Cover = Enums.CoverType.hardcover_binding_No_7B,
                    PhotoPath = "/img/noPicture.png"
                },

                new()
                {
                    Id = 4,
                    Name = "Евгений Онегин",
                    Author= "Александр Сергеевич Пушкин",
                    NumberOfPages = 224,
                    Cost = 400,
                    Description = "«Евгений Онегин» — роман в стихах русского писателя и поэта Александра Сергеевича Пушкина.",
                    Genre = Enums.Genres.novel,
                    Cover = Enums.CoverType.hardcover_HalfLeatherBinding,
                    PhotoPath = "/img/noPicture.png"
                },
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}