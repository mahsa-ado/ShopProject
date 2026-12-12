namespace ShopProject.Infrastructure.Repositories
{
    using Microsoft.EntityFrameworkCore;
    using ShopProject.Domain.DomainModels.ProductsManage;
    using ShopProject.Domain.Services.Contracts;
    using ShopProject.Infrastructure;

    public class ProductCategoryRepository : IProductCategoryRepository
    {
        private readonly ProjectDbContext _projectDbContext;

        #region [- Ctor -]
        public ProductCategoryRepository(ProjectDbContext projectDbContext)
        {
            _projectDbContext = projectDbContext;
        }
        #endregion

        #region [- Insert() -]
        public async Task Insert(ProductCategory productCategory)
        {
            try
            {
                _projectDbContext.ProductCategorys.Add(productCategory);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- Update() -]
        public async Task Update(ProductCategory productCategory)
        {
            try
            {
                _projectDbContext.ProductCategorys.Update(productCategory);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- Delete() -]
        public async Task Delete(ProductCategory productCategory)
        {
            try
            {
                _projectDbContext.ProductCategorys.Remove(productCategory);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectAllProductCategories() -]
        public async Task<List<ProductCategory>> SelectAllProductCategories()
        {
            try
            {
                return await _projectDbContext.ProductCategorys.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectProductCategoryById() -]
        public async Task<ProductCategory?> SelectProductCategoryById(int id)
        {
            try
            {
                return await _projectDbContext.ProductCategorys
                                                .AsNoTracking()
                          .FirstOrDefaultAsync(p => p.Id == id);
            
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- HasProducts() -]
        public async Task<bool> HasProducts(int categoryId)
        {
            try
            {
                return await _projectDbContext.Products.AnyAsync(product => product.CategoryId == categoryId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
