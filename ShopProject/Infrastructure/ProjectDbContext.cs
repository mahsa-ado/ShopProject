using Microsoft.EntityFrameworkCore;
using ShopProject.Domain.DomainModels.Orders;
using ShopProject.Domain.DomainModels.Payments;
using ShopProject.Domain.DomainModels.Products;
using ShopProject.Domain.DomainModels.ProductsManage;
using ShopProject.Domain.DomainModels.ShoppingCarts;
using ShopProject.Domain.DomainModels.Users;

namespace ShopProject.Infrastructure
{
    public class ProjectDbContext : DbContext
    {
        public ProjectDbContext(DbContextOptions<ProjectDbContext> options)
           : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductCategory> ProductCategorys { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Peyment> Peyments { get; set; }

        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<User> Users { get; set; }





    }
}
