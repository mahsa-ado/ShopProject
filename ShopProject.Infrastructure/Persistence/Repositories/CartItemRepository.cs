using Microsoft.EntityFrameworkCore;
using ShopProject.Domain.Entities.ShoppingCarts;
using ShopProject.Domain.Repositories;
using ShopProject.Infrastructure.Persistence;

namespace ShopProject.Infrastructure.Persistence.Repositories
{
    public class CartItemRepository : ICartItemRepository
    {
        private readonly ProjectDbContext _projectDbContext;

        #region [- Ctor() -]
        public CartItemRepository(ProjectDbContext projectDbContext)
        {
            _projectDbContext = projectDbContext;
        }
        #endregion

        #region [- InsertCartItem() -]
        public async Task InsertCartItem(CartItem cartItem)
        {
            try
            {
                _projectDbContext.CartItems.Add(cartItem);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- UpdateCartItem() -]
        public async Task UpdateCartItem(CartItem cartItem)
        {
            try
            {
                _projectDbContext.CartItems.Update(cartItem);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- DeleteCartItem() -]
        public async Task DeleteCartItem(CartItem cartItem)
        {
            try
            {
                _projectDbContext.CartItems.Remove(cartItem);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectCartItemById() -]
        public async Task<CartItem?> SelectCartItemById(int id)
        {
            try
            {
                return await _projectDbContext.CartItems
                    .AsNoTracking()
                    .FirstOrDefaultAsync(cartItem => cartItem.Id == id);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectCartItemsByCartId() -]
        public async Task<List<CartItem>> SelectCartItemsByCartId(int cartId)
        {
            return await _projectDbContext.CartItems
                .AsNoTracking()
                .Where(cartItem => cartItem.CartId == cartId)
                .ToListAsync();
        } 
        #endregion
    }
}
