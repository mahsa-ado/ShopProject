namespace ShopProject.Application.Services
{
    using ShopProject.Application.Common;
    using ShopProject.Application.Contracts;
    using ShopProject.Application.Dtos.OrderDtos;
    using ShopProject.Application.Dtos.ProductCategoryDtos;
    using ShopProject.Application.Security;
    using ShopProject.Domain.Entities.Orders;
    using ShopProject.Domain.Entities.Products;
    using ShopProject.Domain.Repositories;

    public class ProductCategoryService : IProductCategoryService
    {
        private readonly IProductCategoryRepository _productCategoryRepository;
        private readonly ICurrentUserService _currentUserService;

        #region [- Ctor -]
        public ProductCategoryService(IProductCategoryRepository productCategoryRepository, ICurrentUserService currentUserService  )
        {
            _productCategoryRepository = productCategoryRepository;
            _currentUserService = currentUserService;
        }
        #endregion

        #region [- PutProductCategory() -]
        public async Task<ServiceResult<GetProductCategoryDto>> PutProductCategory(int id,PutProductCategoryDto putProductCategoryDto)
        {
            if (putProductCategoryDto is null)
            {
                return ServiceResult<GetProductCategoryDto>.BadRequest("Category data was not provided.");
            }

            if ( id<=0)
            {
                return ServiceResult<GetProductCategoryDto>.BadRequest("Category data was not provided.");
            }

            if (!_currentUserService.IsAdmin)
            {
                return ServiceResult<GetProductCategoryDto>.Forbidden("just admin allow to access this category.");
            }

            var productCategory = await _productCategoryRepository.SelectProductCategoryById(id);
            if (productCategory is null)
            {
                return ServiceResult<GetProductCategoryDto>.NotFound("Category was not found.");
            }

            // PutProductCategoryDto --> ProductCategory برای ذخیره در دیتابیس
            productCategory.CategoryName = putProductCategoryDto.CategoryName;
            await _productCategoryRepository.Update(productCategory);

            // ProductCategory --> GetProductCategoryDto برای پاسخ به کاربر
            var productCategoryDto = new GetProductCategoryDto
            {
                Id = productCategory.Id,
                CategoryName = productCategory.CategoryName
            };

            return ServiceResult<GetProductCategoryDto>.Success(productCategoryDto);
        }
        #endregion

        #region [- DeleteProductCategory() -]
        public async Task<ServiceResult<GetProductCategoryDto>> DeleteProductCategory(DeleteProductCategoryDto deleteProductCategoryDto)
        {
            if (deleteProductCategoryDto.Id <= 0)
            {
                return ServiceResult<GetProductCategoryDto>.BadRequest("The category ID is invalid.");
            }
            if (!_currentUserService.IsAdmin)
            {
                return ServiceResult<GetProductCategoryDto>.Forbidden("just admin allow to access this category.");
            }

            var productCategory = await _productCategoryRepository.SelectProductCategoryById(deleteProductCategoryDto.Id);
            if (productCategory is null)
            {
                return ServiceResult<GetProductCategoryDto>.NotFound("Category was not found.");
            }

            if (await _productCategoryRepository.HasProducts(deleteProductCategoryDto.Id))
            {
                return ServiceResult<GetProductCategoryDto>.BadRequest("Category cannot be deleted while it has products.");
            }

            // ProductCategory --> GetProductCategoryDto برای پاسخ به کاربر
            var productCategoryDto = new GetProductCategoryDto
            {
                Id = productCategory.Id,
                CategoryName = productCategory.CategoryName
            };

            await _productCategoryRepository.Delete(productCategory);
            return ServiceResult<GetProductCategoryDto>.Success(productCategoryDto);
        }
        #endregion

        #region [- PostProductCategory() -]
        public async Task<ServiceResult<GetProductCategoryDto>> PostProductCategory(PostProductCategoryDto postProductCategoryDto)
        {
            if (postProductCategoryDto is null)
            {
                return ServiceResult<GetProductCategoryDto>.BadRequest("Category data was not provided.");
            }
            if (!_currentUserService.IsAdmin)
            {
                return ServiceResult<GetProductCategoryDto>.Forbidden("just admin allow to access this category.");
            }


            // PostProductCategoryDto --> ProductCategory برای ذخیره در دیتابیس
            var productCategory = new ProductCategory
            {
                CategoryName = postProductCategoryDto.CategoryName
            };

            await _productCategoryRepository.Insert(productCategory);

            // ProductCategory --> GetProductCategoryDto برای پاسخ به کاربر
            var productCategoryDto = new GetProductCategoryDto
            {
                Id = productCategory.Id,
                CategoryName = productCategory.CategoryName
            };

            return ServiceResult<GetProductCategoryDto>.Created(productCategoryDto);
        }
        #endregion

        #region [- GetAllProductCategories() -]
        public async Task<ServiceResult<List<GetProductCategoryDto>>> GetAllProductCategories()
        {
            var productCategories = await _productCategoryRepository.SelectAllProductCategories();
            var productCategoryList = new List<GetProductCategoryDto>();

            foreach (var productCategory in productCategories)
            {
                var productCategoryDto = new GetProductCategoryDto
                {
                    Id = productCategory.Id,
                    CategoryName = productCategory.CategoryName
                };

                productCategoryList.Add(productCategoryDto);
            }

            return ServiceResult<List<GetProductCategoryDto>>.Success(productCategoryList);
        }
        #endregion

        #region [- GetByIdProductCategory() -]
        public async Task<ServiceResult<GetProductCategoryDto?>> GetByIdProductCategory(int id)
        {
            if (id <= 0)
            {
                return ServiceResult<GetProductCategoryDto?>.BadRequest("The category ID is invalid.");
            }

            var productCategory = await _productCategoryRepository.SelectProductCategoryById(id);
            if (productCategory is null)
            {
                return ServiceResult<GetProductCategoryDto?>.NotFound("Category was not found.");
            }

            var productCategoryDto = new GetProductCategoryDto
            {
                Id = productCategory.Id,
                CategoryName = productCategory.CategoryName
            };

            return ServiceResult<GetProductCategoryDto?>.Success(productCategoryDto);
        }
        #endregion
    }
}
