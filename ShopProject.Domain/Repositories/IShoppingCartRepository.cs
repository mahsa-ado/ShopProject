using ShopProject.Domain.Entities.ShoppingCarts;

namespace ShopProject.Domain.Repositories
{
    public interface IShoppingCartRepository
    {
        #region [- InsertItemInShoppingCart() -]
        Task InsertItemInShoppingCart(ShoppingCart shoppingCart);
        #endregion

        #region [- UpdateShoppingCart() -]
        Task UpdateShoppingCart(ShoppingCart shoppingCart);
        #endregion

        #region [- DeleteItemInShoppingCart() -]
        Task DeleteItemInShoppingCart(ShoppingCart shoppingCart);
        #endregion

        #region [- SelectShoppingCartById() -]
        Task<ShoppingCart?> SelectShoppingCartById(int id);
        #endregion

        #region [- SelectShoppingCartByOrderId() -]
        Task<ShoppingCart?> SelectShoppingCartByOrderId(int orderId);
        #endregion
    }
}
