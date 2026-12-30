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
            builder.HasOne(cart => cart.User)
                   .WithOne(u => u.ShoppingCart)
                   .HasForeignKey<ShoppingCart>(cart => cart.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
            //just one ShoppingCart foreach UserId
            builder.HasIndex(cart => cart.UserId)
                .IsUnique();

        }
    }
}
