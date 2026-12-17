using ShopProject.Application.Common;
using ShopProject.Application.Dtos.ShoppingCartDtos;

namespace ShopProject.Application.Contracts
{
    public interface IShoppingCartService
    {
        #region [- Put() -]
        Task<ServiceResult<GetShoppingCartDto>> Put(int id, PutShoppingCartDto putShoppingCartDto);
        #endregion

        #region [- Post() -]
        Task<ServiceResult<GetShoppingCartDto>> Post(PostShoppingCartDto postShoppingCartDto);
        #endregion

        #region [- Delete() -]
        Task<ServiceResult<GetShoppingCartDto>> Delete(DeleteShoppingCartDto deleteShoppingCartDto);
        #endregion

        #region [- GetShoppingCartById() -]
        Task<ServiceResult<GetShoppingCartDto?>> GetShoppingCartById(int id);
        #endregion

        #region [- GetShoppingCartByOrderId() -]
        Task<ServiceResult<GetShoppingCartDto?>> GetShoppingCartByOrderId(int orderId);
        #endregion
    }
}
