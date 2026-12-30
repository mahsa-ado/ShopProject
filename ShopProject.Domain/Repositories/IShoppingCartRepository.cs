using ShopProject.Domain.Entities.ShoppingCarts;

namespace ShopProject.Domain.Repositories
{
    public interface IShoppingCartRepository
    {
        #region [- Insert() -]
        Task Insert(ShoppingCart shoppingCart);
        #endregion

        #region [- Update() -]
        Task Update(ShoppingCart shoppingCart);
        #endregion

        #region [- Delete() -]
        Task Delete(ShoppingCart shoppingCart);
        #endregion

        #region [- SelectShoppingCartById() -]
        Task<ShoppingCart?> SelectShoppingCartById(int id);
        #endregion

        #region [- SelectShoppingCartByUserId() -]
        Task<ShoppingCart?> SelectShoppingCartByUserId(int userId);

        #endregion
    }
}
