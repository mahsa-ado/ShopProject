using ShopProject.Domain.DomainModels.Orders;

namespace ShopProject.Domain.DomainModels.ShoppingCarts
{
    public class ShoppingCart
    {
        public int Id { get; set; }
        public int OrderId {  get; set; }
        public Order Order { get; set; }
    }
}
