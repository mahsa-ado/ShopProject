using ShopProject.Domain.Enums;

namespace ShopProject.ApplicationServices.Dtos.Orders
{
    public class PutOrderDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; }
    }
}
