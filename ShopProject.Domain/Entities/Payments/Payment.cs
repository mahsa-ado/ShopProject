using ShopProject.Domain.Entities.Orders;
using ShopProject.Domain.Enums;

namespace ShopProject.Domain.Entities.Payments
{
    public class Payment
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int UserId {  get; set; }
        public decimal Amount { get; set; }
        public PaymentStatus Status {  get; set; }
        public DateTime PaymentDate{  get; set; }
        public Order? Order { get; set; }
    }
}
