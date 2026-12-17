using ShopProject.Domain.Entities.Products;

namespace ShopProject.Application.Dtos.ProductDtos
{
    public class PostProductDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? CategoryName { get; set; }
        public int CategoryId { get; set; }

    }
}
