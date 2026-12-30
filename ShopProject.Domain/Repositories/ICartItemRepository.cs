using ShopProject.Domain.Entities.ShoppingCarts;

namespace ShopProject.Domain.Repositories
{
    public interface ICartItemRepository
    {
        #region [- Insert() -]
        Task Insert(CartItem cartItem);
        #endregion

        #region [- Update() -]
        Task Update(CartItem cartItem);
        #endregion

        #region [- Delete() -]
        Task Delete(CartItem cartItem);
        #endregion

        #region [- SelectByIdCartItem() -]
        Task<CartItem?> SelectByIdCartItem(int id);
        #endregion

        #region [- SelectByCartIdCartItems() -]
        Task<List<CartItem>> SelectByCartIdCartItems(int cartId);

        #endregion    }
    }
}
