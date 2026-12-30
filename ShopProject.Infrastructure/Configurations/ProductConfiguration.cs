using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopProject.Domain.Entities.Products;

namespace ShopProject.Infrastructure.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    { 
        public void Configure(EntityTypeBuilder<Product> builder)
        {

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name).
                IsRequired().
                HasMaxLength(150);

            builder.Property(p => p.Price).
                HasPrecision(18, 2);

            builder.Property(product => product.Stock).IsRequired();
            builder.ToTable(table => table.HasCheckConstraint(  "CK_Products_Stock_NonNegative","[Stock] >= 0"));

            builder.HasOne<ProductCategory>()
                .WithMany()
                .HasForeignKey(product => product.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
