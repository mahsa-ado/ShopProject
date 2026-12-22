using ShopProject.Application.Common;
using ShopProject.Application.Dtos.ShoppingCartDtos;

namespace ShopProject.Application.Contracts
{
    public interface IShoppingCartService
    {
       
        #region [- Post() -]
        Task<ServiceResult<GetShoppingCartDto>> Post(PostShoppingCartDto postShoppingCartDto);
        #endregion

        #region [- Delete() -]
        Task<ServiceResult<GetShoppingCartDto>> Delete(DeleteShoppingCartDto deleteShoppingCartDto);
        #endregion

        #region [- GetShoppingCartById() -]
        Task<ServiceResult<GetShoppingCartDto?>> GetShoppingCartById(int id);
        #endregion

       
    }
}
