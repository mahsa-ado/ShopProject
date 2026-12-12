using ShopProject.Domain.DomainModels.ProductsManage;

namespace ShopProject.Domain.Services.Contracts
{
    public interface IProductCategoryRepository
    {
        #region [- Insert() -]
        Task Insert(ProductCategory productCategory);
        #endregion

        #region [- Update() -]
        Task Update(ProductCategory productCategory);
        #endregion

        #region [- Delete() -]
        Task Delete(ProductCategory productCategory);
        #endregion

        #region [- SelectAllProductCategories() -]
        Task<List<ProductCategory>> SelectAllProductCategories();
        #endregion

        #region [- SelectProductCategoryById() -]
        Task<ProductCategory?> SelectProductCategoryById(int id);
        #endregion

        #region [- HasProducts() -]
        Task<bool> HasProducts(int categoryId);
        #endregion
    }
}
