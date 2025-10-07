using E_Commerce.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;


namespace E_Commerce.Persistence.Context
{
     internal class ApplicationDbContext(DbContextOptions <ApplicationDbContext> options)
        : DbContext(options)
     {
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductBrand> ProductBrands { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }


        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
     }
}
