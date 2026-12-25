using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.ProductCategoryDtos
{
    public class DeleteProductCategoryDto
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }
    }
}
