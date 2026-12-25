using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.CartItemDtos
{
    public class PostCartItemDto
    {
        [Range(1, int.MaxValue)]
        public int CartId { get; set; }

        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
