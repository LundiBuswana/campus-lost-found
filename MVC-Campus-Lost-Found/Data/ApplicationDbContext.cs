using Microsoft.EntityFrameworkCore;
using MVC_Campus_Lost_Found.Models;

namespace MVC_Campus_Lost_Found.Data
{
    // This class is my link to the database. Each DbSet is one table.
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Item> Items { get; set; } = null!;
        public DbSet<AppUser> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Two admins can never have the same username
            modelBuilder.Entity<AppUser>().HasIndex(u => u.Username).IsUnique();

            // My seed data for Items. EF puts these rows in the database for me.
            // I use fixed dates, because seed data must not change every time I build.
            modelBuilder.Entity<Item>().HasData(
                new Item { ItemID = 1, ItemName = "Black Backpack", Description = "Black Nike backpack with a laptop inside", Category = "Bags", LocationFound = "Library entrance", DateFound = new DateTime(2026, 10, 12), Claimed = false },
                new Item { ItemID = 2, ItemName = "Casio Calculator", Description = "Scientific calculator, name scratched off", Category = "Stationery", LocationFound = "Lecture Hall B", DateFound = new DateTime(2026, 10, 14), Claimed = false },
                new Item { ItemID = 3, ItemName = "Samsung Phone", Description = "Blue case with a cracked screen protector", Category = "Electronics", LocationFound = "Cafeteria", DateFound = new DateTime(2026, 10, 15), Claimed = false },
                new Item { ItemID = 4, ItemName = "Student Card Holder", Description = "Brown leather card holder", Category = "Other", LocationFound = "Bus stop", DateFound = new DateTime(2026, 10, 16), Claimed = false },
                new Item { ItemID = 5, ItemName = "Grey Hoodie", Description = "Grey hoodie, size M, left on a bench", Category = "Clothing", LocationFound = "Sports field", DateFound = new DateTime(2026, 10, 18), Claimed = false },
                new Item { ItemID = 6, ItemName = "Water Bottle", Description = "Green steel bottle", Category = "Other", LocationFound = "Gym", DateFound = new DateTime(2026, 10, 10), Claimed = true, ClaimentName = "Sipho Dlamini" }
            );

            // My seed admin. This is the SHA-256 hash of the password Admin@2026
            modelBuilder.Entity<AppUser>().HasData(
                new AppUser { UserID = 1, Username = "admin", PasswordHash = "a36aef5a11c4073fbe60314fc9df530a9d5f986533594d1f5190742ff9e0e408" }
            );
        }
    }
}