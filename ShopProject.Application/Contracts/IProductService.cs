using ShopProject.Application.Common;
using ShopProject.Application.Dtos.ProductDtos;

namespace ShopProject.Application.Contracts
{
    public interface IProductService
    {
        #region [- PutProduct() -]
        Task<ServiceResult<GetProductDto>> PutProduct(int id, PutProductDto putProductDto);
        #endregion

        #region [- DeleteProduct() -]
        Task<ServiceResult<GetProductDto>> DeleteProduct(DeleteProductDto deleteProductDto);
        #endregion

        #region [- PostProduct() -]
        Task<ServiceResult<GetProductDto>> PostProduct(PostProductDto postProductDto);
        #endregion

        #region [- GetAllProducts() -]
        Task <ServiceResult<List<GetProductDto?>>> GetAllProducts();
        #endregion

        #region [- GetByIdProduct() -]
        Task <ServiceResult <GetProductDto?>> GetByIdProduct(int id);
        #endregion

    }
}
