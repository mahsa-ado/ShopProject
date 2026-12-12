using ShopProject.Domain.DomainModels.Products;

namespace ShopProject.Domain.Services.Contracts
{
    public interface IProductRepository
    {
        Task Insert(Product product);
        Task Update (Product product);
        Task Delete(Product product);
        Task<Product?> SelectProductById(int Id);
        Task  <List < Product? >> SelectAllProducts();

    }
}
