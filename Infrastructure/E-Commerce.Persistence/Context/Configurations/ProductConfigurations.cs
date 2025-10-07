using E_Commerce.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;


namespace E_Commerce.Persistence.Context.Configurations
{
    internal class ProductConfigurations : IEntityTypeConfiguration<Product>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Product> builder)
        {
            builder.Property(p => p.Name)
                .HasColumnType("varchar")
                .HasMaxLength(256)
                .IsRequired(true);
            builder.Property(p => p.Description)
                .HasColumnType("varchar")
                .HasMaxLength(512)
                .IsRequired(true);
            builder.Property(p => p.PictureUrl)
                .HasColumnType("varchar")
                .HasMaxLength(512)
                .IsRequired(true);
            builder.Property(p => p.Price)
                .HasColumnType("decimal(18,2)");


            builder.HasOne(p => p.ProductBrand)
                .WithMany()
                .HasForeignKey(p => p.ProductBrandId)
                .OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(p => p.ProductType)
                .WithMany()
                .HasForeignKey(p => p.ProductTypeId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
