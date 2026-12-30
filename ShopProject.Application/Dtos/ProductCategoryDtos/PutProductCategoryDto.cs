using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.ProductCategoryDtos
{
    public class PutProductCategoryDto
    {
        public string CategoryName { get; set; } = string.Empty;
    }
}
