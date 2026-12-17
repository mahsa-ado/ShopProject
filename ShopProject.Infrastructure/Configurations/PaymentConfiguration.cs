using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopProject.Domain.Entities.Payments;
using ShopProject.Domain.Entities.Users;

namespace ShopProject.Infrastructure.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.HasKey(entity => entity.Id);

            builder.Property(payment => payment.Amount).HasPrecision(18, 2);
            builder.Property(payment => payment.Status).IsRequired();
            builder.Property(payment => payment.PaymentDate).IsRequired();

            builder.HasOne(payment => payment.Order)
                .WithMany()
                .HasForeignKey(payment => payment.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(payment => payment.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
