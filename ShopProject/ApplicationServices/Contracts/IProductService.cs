using Microsoft.Exchange.WebServices.Data;
using ShopProject.ApplicationServices.Common;
using ShopProject.ApplicationServices.Dtos.Products;
using ShopProject.Domain.Services.Contracts;

namespace ShopProject.ApplicationServices.Contracts
{
    public interface IProductService
    {
        #region [- Put() -]
        Task<ServiceResult<GetProductDto>> Put(PutProductDto putProductDto );
        #endregion

        #region [- Delete() -]
        Task<ServiceResult<GetProductDto>> Delete(int id);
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
