namespace ShopProject.Application.Contracts
{
    using ShopProject.Application.Common;
    using ShopProject.Application.Dtos.ProductCategoryDtos;

    public interface IProductCategoryService
    {
        #region [- PutProductCategory() -]
        Task<ServiceResult<GetProductCategoryDto>> PutProductCategory(int id, PutProductCategoryDto putProductCategoryDto);
        #endregion

        #region [- DeleteProductCategory() -]
        Task<ServiceResult<GetProductCategoryDto>> DeleteProductCategory(DeleteProductCategoryDto deleteProductCategoryDto);
        #endregion

        #region [- PostProductCategory() -]
        Task<ServiceResult<GetProductCategoryDto>> PostProductCategory(PostProductCategoryDto postProductCategoryDto);
        #endregion

        #region [- GetAllProductCategories() -]
        Task<ServiceResult<List<GetProductCategoryDto>>> GetAllProductCategories();
        #endregion

        #region [- GetByIdProductCategory() -]
        Task<ServiceResult<GetProductCategoryDto?>> GetByIdProductCategory(int id);
        #endregion
    }
}
