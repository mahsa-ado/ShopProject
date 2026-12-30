using ShopProject.Domain.Entities.ShoppingCarts;

namespace ShopProject.Domain.Entities.Users
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } = Users.Role.Customer;
        public ShoppingCart? ShoppingCart { get; set; }
    }
}
