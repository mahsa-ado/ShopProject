using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.ProductDtos
{
    public class PutProductDto
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName {  get; set; }
    }
}
