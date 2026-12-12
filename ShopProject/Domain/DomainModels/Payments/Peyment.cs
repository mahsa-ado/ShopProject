using ShopProject.Domain.DomainModels.Orders;

namespace ShopProject.Domain.DomainModels.Payments
{
    public class Peyment
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public int Status {  get; set; }
        public Order Order { get; set; }
    }
}
