using ShopProject.Domain.Entities.ShoppingCarts;

namespace ShopProject.Domain.Repositories
{
    public interface ICartItemRepository
    {
        #region [- InsertCartItem() -]
        Task InsertCartItem(CartItem cartItem);
        #endregion

        #region [- UpdateCartItem() -]
        Task UpdateCartItem(CartItem cartItem);
        #endregion

        #region [- DeleteCartItem() -]
        Task DeleteCartItem(CartItem cartItem);
        #endregion

        #region [- SelectCartItemById() -]
        Task<CartItem?> SelectCartItemById(int id);
        #endregion

        Task<List<CartItem>> SelectCartItemsByCartId(int cartId);
    }
}
