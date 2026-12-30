using System.ComponentModel.DataAnnotations;
using ShopProject.Domain.Enums;

namespace ShopProject.Application.Dtos.OrderDtos
{
    public class PutOrderDto
    {
        public OrderStatus Status { get; set; }
    }
}
