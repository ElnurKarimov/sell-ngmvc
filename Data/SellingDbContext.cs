using Microsoft.EntityFrameworkCore;
using SellingPractice.Models;

namespace SellingPractice.Data
{
    public class SellingDbContext : DbContext
    {
        public SellingDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
    }
}
