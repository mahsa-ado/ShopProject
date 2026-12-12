using ShopProject.Domain.DomainModels.Products;

namespace ShopProject.Domain.DomainModels.ShoppingCarts
{
    public class CartItem
    {
        public int Id { get; set; }
        public int CartId { get; set; }
        public int ProductId {  get; set; }
        public int Quantity { get; set; }
        public ShoppingCart ShoppingCart { get; set; }
        public ICollection<Product> Product {  get; set; }
    }
}
