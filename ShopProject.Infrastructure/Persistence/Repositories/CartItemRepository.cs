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

        #region [- Insert() -]
        public async Task Insert(CartItem cartItem)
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

        #region [- Update() -]
        public async Task Update(CartItem cartItem)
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

        #region [- Delete() -]
        public async Task Delete(CartItem cartItem)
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

        #region [- SelectByIdCartItem() -]
        public async Task<CartItem?> SelectByIdCartItem(int id)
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

        #region [- SelectByCartIdCartItems() -]
        public async Task<List<CartItem>> SelectByCartIdCartItems(int cartId)
        {
            return await _projectDbContext.CartItems
                .AsNoTracking()
                .Where(cartItem => cartItem.CartId == cartId)
                .ToListAsync();
        } 
        #endregion
    }
}
