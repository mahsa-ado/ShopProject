using ShopProject.Application.Common;
using ShopProject.Application.Dtos.CartItemDtos;

namespace ShopProject.Application.Contracts
{
    public interface ICartItemService
    {
        #region [- PostCartItem() -]
        Task<ServiceResult<GetCartItemDto>> PostCartItem(PostCartItemDto postCartItemDto);
        #endregion

        #region [- PutCartItem() -]
        Task<ServiceResult<GetCartItemDto>> PutCartItem(int id, PutCartItemDto putCartItemDto);
        #endregion

        #region [- DeleteCartItem() -]
        Task<ServiceResult<GetCartItemDto>> DeleteCartItem(DeleteCartItemDto deleteCartItemDto);
        #endregion

        #region [- GetCartItemsById() -]
        Task<ServiceResult<GetCartItemDto>> GetCartItemsById(int id);
        #endregion

        #region [- GetCartItemsByCartId() -]
        Task<ServiceResult<List<GetCartItemDto>>> GetCartItemsByCartId(int cartId);
        #endregion

    }
}
