using Microsoft.EntityFrameworkCore;
using ShopProject.Domain.Entities.Products;
using ShopProject.Domain.Repositories;
using ShopProject.Infrastructure.Persistence;

namespace ShopProject.Infrastructure.Persistence.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProjectDbContext _projectDbContext;
        #region [- Ctor -]
        public ProductRepository(ProjectDbContext projectDbContext)
        {
            _projectDbContext = projectDbContext;
        } 
        #endregion

        #region [- Insert() -]
        public async Task Insert(Product product)
        {
            try
            {
                _projectDbContext.Add(product);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- Update() -]
        public async Task Update(Product product)
        {
            try
            {
                _projectDbContext.Products.Update(product);
                await _projectDbContext.SaveChangesAsync();
            }
            catch
            {
                throw;
            }
        }
        #endregion

        #region [- Delete() -]
        public async Task Delete(Product product)
        {
            try
            {
                _projectDbContext.Remove(product);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region [- SelectAllProducts() -]
        public async Task<List<Product?>> SelectAllProducts()
        {
            try
            {
                return await _projectDbContext.Products.AsNoTracking().ToListAsync();

            }
            catch
            {
                throw;
            }
        }
        #endregion

        #region [- SelectProductById() -]
        public async Task<Product?> SelectProductById(int id)

        {
            try
            {
                return await _projectDbContext.Products
                        .AsNoTracking()
                        .FirstOrDefaultAsync(p => p.Id == id);
            }
            
            catch
            {
                throw;
            }
        }
        #endregion


    }
}

