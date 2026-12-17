using ShopProject.Domain.Enums;

namespace ShopProject.Application.Dtos.OrderDtos
{
    public class PostOrderDto
    {
        public int UserId { get; set; }
        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; }
    }
}
