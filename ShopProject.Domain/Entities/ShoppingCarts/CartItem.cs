using ShopProject.Domain.Entities.Products;

namespace ShopProject.Domain.Entities.ShoppingCarts
{
    public class CartItem
    {
        public int Id { get; set; }
        public int CartId { get; set; }
        public int ProductId {  get; set; }
        public int Quantity { get; set; }
        public ShoppingCart ShoppingCart { get; set; }
        public Product Product {  get; set; }
    }
}
