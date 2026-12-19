using ShopProject.Domain.Enums;

namespace ShopProject.Application.Dtos.OrderDtos
{
    public class PutOrderDto
    {
        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; }
    }
}
