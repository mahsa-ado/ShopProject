using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopProject.Domain.Entities.Orders;

namespace ShopProject.Infrastructure.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(entity => entity.Id);

            builder.Property(order => order.TotalPrice).HasPrecision(18, 2);
            builder.Property(order => order.Status).IsRequired();

            builder.HasOne(order => order.User)
                .WithMany()
                .HasForeignKey(order => order.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(order => order.ShoppingCart)
                .WithMany()
                .HasForeignKey(order => order.ShoppingCartId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
