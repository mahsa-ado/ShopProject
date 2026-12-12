namespace ShopProject.ApplicationServices.Contracts
{
    using ShopProject.ApplicationServices.Common;
    using ShopProject.ApplicationServices.Dtos.ProductCategories;

    public interface IProductCategoryService
    {
        #region [- Put() -]
        Task<ServiceResult<GetProductCategoryDto>> Put(PutProductCategoryDto putProductCategoryDto);
        #endregion

        #region [- Delete() -]
        Task<ServiceResult<GetProductCategoryDto>> Delete(int id);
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
