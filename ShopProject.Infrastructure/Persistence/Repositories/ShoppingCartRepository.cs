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

        #region [- InsertItemInShoppingCart() -]
        public async Task InsertItemInShoppingCart(ShoppingCart shoppingCart)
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

        #region [- UpdateShoppingCart() -]
        public async Task UpdateShoppingCart(ShoppingCart shoppingCart)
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

        #region [- DeleteItemInShoppingCart() -]
        public async Task DeleteItemInShoppingCart(ShoppingCart shoppingCart)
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
                    .Include(cart=>cart.Order)
                    .FirstOrDefaultAsync(cart => cart.Id == id);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectShoppingCartByOrderId() -]
        public async Task<ShoppingCart?> SelectShoppingCartByOrderId(int orderId)
        {
            try
            {
                return await _projectDbContext.ShoppingCarts
                    .AsNoTracking()
                    .FirstOrDefaultAsync(cart => cart.OrderId == orderId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion


    }
}
