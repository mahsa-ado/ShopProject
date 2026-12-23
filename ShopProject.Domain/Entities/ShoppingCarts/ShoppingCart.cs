using ShopProject.Domain.Entities.Orders;
using ShopProject.Domain.Entities.Users;

namespace ShopProject.Domain.Entities.ShoppingCarts
{
    public class ShoppingCart
    {
        public int Id { get; set; }
        public int UserId {  get; set; }
        public  User User { get; set; } = null!;
        ICollection<CartItem> Items = new List<CartItem>();
    }
}
