using Microsoft.EntityFrameworkCore;
using ShopProject.Domain.Entities.ShoppingCarts;
using ShopProject.Domain.Repositories;
using ShopProject.Infrastructure.Persistence;

namespace ShopProject.Infrastructure.Persistence.Repositories
{
    public class ShoppingCartRepository : IShoppingCartRepository
    {
        private readonly ProjectDbContext _projectDbContext;

        #region [- Ctor() -]
        public ShoppingCartRepository(ProjectDbContext projectDbContext)
        {
            _projectDbContext = projectDbContext;
        }
        #endregion

        #region [- Insert() -]
        public async Task Insert(ShoppingCart shoppingCart)
        {
            try
            {
                 _projectDbContext.ShoppingCarts.Add(shoppingCart);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- Update() -]
        public async Task Update(ShoppingCart shoppingCart)
        {
            try
            {
                _projectDbContext.ShoppingCarts.Update(shoppingCart);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- Delete() -]
        public async Task Delete(ShoppingCart shoppingCart)
        {
            try
            {
                _projectDbContext.ShoppingCarts.Remove(shoppingCart);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectShoppingCartById() -]
        public async Task<ShoppingCart?> SelectShoppingCartById(int id)
        {
            try
            {
                return await _projectDbContext.ShoppingCarts
                    .AsNoTracking()
                    .FirstOrDefaultAsync(cart => cart.Id == id);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectShoppingCartByUserId() -]
        public async Task<ShoppingCart?> SelectShoppingCartByUserId(int userId)
        {
            return await _projectDbContext.ShoppingCarts
                .AsNoTracking()
                .FirstOrDefaultAsync(cart => cart.UserId == userId);
        } 
        #endregion

    }
}
