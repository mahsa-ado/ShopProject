using ShopProject.Domain.Entities.Orders;
using ShopProject.Domain.Entities.Products;

using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.OrderItemDtos
{
    public class DeleteOrderItemDto
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }
        
    }
}
