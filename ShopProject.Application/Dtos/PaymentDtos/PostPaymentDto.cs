using ShopProject.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopProject.Application.Dtos.PaymentDtos
{
    public class PostPaymentDto
    {
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public int Id { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
