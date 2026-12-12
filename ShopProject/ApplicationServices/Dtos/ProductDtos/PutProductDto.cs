using ShopProject.Domain.DomainModels.ProductsManage;

namespace ShopProject.ApplicationServices.Dtos.Products
{
    public class PutProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
        public ProductCategory? CategoryName {  get; set; }
    }
}
