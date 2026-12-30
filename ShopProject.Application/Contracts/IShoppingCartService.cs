using ShopProject.Application.Common;
using ShopProject.Application.Dtos.ShoppingCartDtos;

namespace ShopProject.Application.Contracts
{
    public interface IShoppingCartService
    {

        #region [- PostShoppingCart() -]
        Task<ServiceResult<GetShoppingCartDto>> PostShoppingCart();
        #endregion

        #region [- DeleteShoppingCart() -]
        Task<ServiceResult<GetShoppingCartDto>> DeleteShoppingCart(DeleteShoppingCartDto deleteShoppingCartDto);
        #endregion

        #region [- GetByIdShoppingCart() -]
        Task<ServiceResult<GetShoppingCartDto?>> GetByIdShoppingCart(int id);
        #endregion

       
    }
}
