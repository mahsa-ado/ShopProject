using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.ShoppingCartDtos
{
    public class DeleteShoppingCartDto
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }
    }
}
