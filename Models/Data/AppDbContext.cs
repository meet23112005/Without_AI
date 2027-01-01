using Microsoft.EntityFrameworkCore;
using MyFirstWithoutInternetMVCApp.Models.Entity;

namespace MyFirstWithoutInternetMVCApp.Models.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Category>().HasData(
            //    new Category { ID= Guid.NewGuid(),
            //        Name = "Technology",
            //        Description = "Devices and gadgets related to technology."
            //    },
            //    new Category
            //    {
            //        ID = Guid.NewGuid(),
            //        Name = "Furniture",
            //        Description = "Table, Chair, Bed etc."
            //    },
            //    new Category
            //    {
            //        ID = Guid.NewGuid(),
            //        Name = "Clothes",
            //        Description = "All wearable Product like saree,kurta, shirt."
            //    },
            //    new Category
            //    {
            //        ID = Guid.NewGuid(),
            //        Name = "Glossery",
            //        Description = "All type of luxury grocessries available."
            //    });
        }
    }
}
