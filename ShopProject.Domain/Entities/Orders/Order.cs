using ShopProject.Domain.Entities.ShoppingCarts;
using ShopProject.Domain.Entities.Users;
using ShopProject.Domain.Enums;


namespace ShopProject.Domain.Entities.Orders
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId {  get; set; }
        public decimal TotalPrice {  get; set; }
        public int ShoppingCartId { get; set; }
        public OrderStatus Status {  get; set; }
        public User User { get; set; } 
        public ShoppingCart? ShoppingCart {  get; set; }


    }
}
