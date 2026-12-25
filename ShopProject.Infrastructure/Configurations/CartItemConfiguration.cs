using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopProject.Domain.Entities.ShoppingCarts;

namespace ShopProject.Infrastructure.Configurations
{
    public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            builder.HasKey(entity => entity.Id);

            builder.Property(item => item.Quantity).IsRequired();

            builder.HasOne(item => item.ShoppingCart)
                .WithMany("Items")
                .HasForeignKey(item => item.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(item => item.Product)
                .WithMany()
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(item => new { item.CartId, item.ProductId })
                .IsUnique();

        }
    }
}
