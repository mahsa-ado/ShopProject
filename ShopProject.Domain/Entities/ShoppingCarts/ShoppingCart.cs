using ShopProject.Domain.Entities.Orders;

namespace ShopProject.Domain.Entities.ShoppingCarts
{
    public class ShoppingCart
    {
        public int Id { get; set; }
        public int OrderId {  get; set; }
        public Order Order { get; set; }
        ICollection<CartItem> Items = new List<CartItem>();
    }
}
