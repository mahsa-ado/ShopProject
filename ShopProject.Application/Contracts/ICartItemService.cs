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

        #region [- GetByIdCartItems() -]
        Task<ServiceResult<GetCartItemDto>> GetByIdCartItems(int id);
        #endregion

        #region [- GetByShoppingCartIdCartItems() -]
        Task<ServiceResult<List<GetCartItemDto>>> GetByShoppingCartIdCartItems(int cartId);
        #endregion

    }
}
