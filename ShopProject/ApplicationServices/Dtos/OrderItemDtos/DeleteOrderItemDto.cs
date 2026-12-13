using ShopProject.Domain.DomainModels.Orders;
using ShopProject.Domain.DomainModels.Products;

namespace ShopProject.ApplicationServices.Dtos.OrderItems
{
    public class DeleteOrderItemDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public Product Product { get; set; }
    }
}
