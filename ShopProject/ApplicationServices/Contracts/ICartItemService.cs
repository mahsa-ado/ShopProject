using ShopProject.ApplicationServices.Common;
using ShopProject.ApplicationServices.Dtos.CartItems;

namespace ShopProject.ApplicationServices.Contracts
{
    public interface ICartItemService
    {
        #region [- PostCartItem() -]
        Task<ServiceResult<GetCartItemDto>> PostCartItem(PostCartItemDto postCartItemDto);
        #endregion

        #region [- PutCartItem() -]
        Task<ServiceResult<GetCartItemDto>> PutCartItem(PutCartItemDto putCartItemDto);
        #endregion

        #region [- Delete() -]
        Task<ServiceResult<GetCartItemDto>> Delete(DeleteCartItemDto deleteCartItemDto);
        #endregion

        #region [- IncreaseQuantity() -]
        Task<ServiceResult<GetCartItemDto>> IncreaseQuantity(int cartItemId, int amount);
        #endregion

        #region [- DecreaseQuantity() -]
        Task<ServiceResult<GetCartItemDto>> DecreaseQuantity(int cartItemId, int amount);
        #endregion

        #region [- SetQuantity() -]
        Task<ServiceResult<GetCartItemDto>> SetQuantity(int cartItemId, int quantity);
        #endregion
    }
}
