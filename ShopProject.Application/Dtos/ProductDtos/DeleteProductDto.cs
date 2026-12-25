using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.ProductDtos
{
    public class DeleteProductDto
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }
    }
}
