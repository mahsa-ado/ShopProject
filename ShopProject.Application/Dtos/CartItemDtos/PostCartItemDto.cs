using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.CartItemDtos
{
    public class PostCartItemDto
    {
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
