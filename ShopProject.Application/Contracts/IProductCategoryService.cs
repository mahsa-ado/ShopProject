namespace ShopProject.Application.Contracts
{
    using ShopProject.Application.Common;
    using ShopProject.Application.Dtos.ProductCategoryDtos;

    public interface IProductCategoryService
    {
        #region [- Put() -]
        Task<ServiceResult<GetProductCategoryDto>> Put(int id, PutProductCategoryDto putProductCategoryDto);
        #endregion

        #region [- Delete() -]
        Task<ServiceResult<GetProductCategoryDto>> Delete(DeleteProductCategoryDto deleteProductCategoryDto);
        #endregion

        #region [- Post() -]
        Task<ServiceResult<GetProductCategoryDto>> Post(PostProductCategoryDto postProductCategoryDto);
        #endregion

        #region [- GetAllProductCategories() -]
        Task<ServiceResult<List<GetProductCategoryDto>>> GetAllProductCategories();
        #endregion

        #region [- GetProductCategoryById() -]
        Task<ServiceResult<GetProductCategoryDto?>> GetProductCategoryById(int id);
        #endregion
    }
}
