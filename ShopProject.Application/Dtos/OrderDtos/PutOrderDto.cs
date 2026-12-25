using System.ComponentModel.DataAnnotations;
using ShopProject.Domain.Enums;

namespace ShopProject.Application.Dtos.OrderDtos
{
    public class PutOrderDto
    {
        [EnumDataType(typeof(OrderStatus))]
        public OrderStatus Status { get; set; }
    }
}
