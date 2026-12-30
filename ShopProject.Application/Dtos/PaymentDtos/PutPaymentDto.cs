using ShopProject.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.PaymentDtos
{
    public class PutPaymentDto
    {
        public PaymentStatus Status { get; set; }
    }
}
