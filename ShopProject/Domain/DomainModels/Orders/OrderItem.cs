using ShopProject.Domain.DomainModels.Products;

namespace ShopProject.Domain.DomainModels.Orders
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public decimal UnitPrice {  get; set; }
        public int Quantity { get; set; }
        public Order Order { get; set; }
        public ICollection<Product>Product { get; set; }
    }
}
