using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopProject.Domain.Entities.ShoppingCarts;

namespace ShopProject.Infrastructure.Configurations
{
    public class ShoppingCartConfiguration : IEntityTypeConfiguration<ShoppingCart>
    {
        public void Configure(EntityTypeBuilder<ShoppingCart> builder)
        {
            builder.HasKey(entity => entity.Id);

            builder.HasOne(cart => cart.Order)
                .WithOne()
                .HasForeignKey<ShoppingCart>(cart => cart.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
