using ShopProject.Domain.Entities.Users;
using ShopProject.Domain.Enums;

namespace ShopProject.Application.Dtos.OrderDtos
{
    public class GetOrderDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; }
    }
}
