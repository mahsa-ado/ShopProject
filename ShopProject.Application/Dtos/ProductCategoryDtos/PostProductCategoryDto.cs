using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.ProductCategoryDtos
{
    public class PostProductCategoryDto
    {
        [Required]
        [StringLength(150)]
        public string CategoryName { get; set; } = string.Empty;
    }
}
