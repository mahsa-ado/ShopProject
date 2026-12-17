using ShopProject.Domain.Entities.Orders;
using ShopProject.Domain.Entities.Products;

namespace ShopProject.Application.Dtos.OrderItemDtos
{
    public class GetOrderItemDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice {  get; set; }

    }
}
