using ShopProject.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopProject.Application.Dtos.PaymentDtos
{
    public class GetPaymentDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
