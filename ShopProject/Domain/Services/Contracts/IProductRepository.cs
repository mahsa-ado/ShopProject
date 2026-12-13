using ShopProject.Domain.DomainModels.Products;

namespace ShopProject.Domain.Services.Contracts
{
    public interface IProductRepository
    {
        #region [- Insert() -]
        Task Insert(Product product);
        #endregion

        #region [- Update() -]
        Task Update (Product product);
        #endregion

        #region [- Delete() -]
        Task Delete(Product product);
        #endregion

        #region [- SelectProductById() -]
        Task<Product?> SelectProductById(int id);
        #endregion

        #region [- SelectAllProducts() -]
        Task  <List < Product? >> SelectAllProducts();
        #endregion

    }
}
