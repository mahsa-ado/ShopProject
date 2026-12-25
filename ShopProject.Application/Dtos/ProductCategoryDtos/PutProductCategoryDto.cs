using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.ProductCategoryDtos
{
    public class PutProductCategoryDto
    {
        [Required]
        [StringLength(150)]
        public string CategoryName { get; set; } = string.Empty;
    }
}
