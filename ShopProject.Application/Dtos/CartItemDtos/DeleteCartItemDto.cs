using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.CartItemDtos
{
    public class DeleteCartItemDto
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }
    }
}
