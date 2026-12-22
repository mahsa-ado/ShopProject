using ShopProject.Application.Common;
using ShopProject.Application.Dtos.ProductDtos;

namespace ShopProject.Application.Contracts
{
    public interface IProductService
    {
        #region [- Put() -]
        Task<ServiceResult<GetProductDto>> Put(int id, PutProductDto putProductDto);
        #endregion

        #region [- Delete() -]
        Task<ServiceResult<GetProductDto>> Delete(DeleteProductDto deleteProductDto);
        #endregion

        #region [- Post() -]
        Task<ServiceResult<GetProductDto>> Post(PostProductDto postProductDto);
        #endregion

        #region [- GetAllProducts() -]
        Task <ServiceResult<List<GetProductDto?>>> GetAllProducts();
        #endregion

        #region [- GetProductById() -]
        Task <ServiceResult <GetProductDto?>> GetProductById(int id);
        #endregion

    }
}
