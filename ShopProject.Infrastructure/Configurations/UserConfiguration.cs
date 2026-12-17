using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopProject.Domain.Entities.Users;

namespace ShopProject.Infrastructure.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(entity => entity.Id);

            builder.Property(user => user.Name).IsRequired().HasMaxLength(150);
            builder.Property(user => user.Email).IsRequired().HasMaxLength(254);
            builder.Property(user => user.Password).IsRequired();
            builder.Property(user => user.Role).IsRequired();

            builder.HasIndex(user => user.Email).IsUnique();
        }
    }
}
