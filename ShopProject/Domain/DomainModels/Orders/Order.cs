using ShopProject.Domain.DomainModels.Users;
using ShopProject.Domain.Enums;


namespace ShopProject.Domain.DomainModels.Orders
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId {  get; set; }
        public decimal TotalPrice {  get; set; }
        public OrderStatus Status {  get; set; }
        public User User { get; set; } 

    }
}
