using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopProject.Domain.Entities.Products;

namespace ShopProject.Infrastructure.Configurations
{
    public class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
    {
        public void Configure(EntityTypeBuilder<ProductCategory> builder)
        {
            builder.HasKey(entity => entity.Id);
            builder.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Users_Id_Positive",
                    "[Id] >= 1");
            });

            builder.Property(category => category.CategoryName).IsRequired().HasMaxLength(150);
        }
    }
}
