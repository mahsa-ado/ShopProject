namespace ShopProject.ApplicationServices.Services
{
    using ShopProject.ApplicationServices.Common;
    using ShopProject.ApplicationServices.Contracts;
    using ShopProject.ApplicationServices.Dtos.ProductCategories;
    using ShopProject.Domain.DomainModels.ProductsManage;
    using ShopProject.Domain.Services.Contracts;

    public class ProductCategoryService : IProductCategoryService
    {
        private readonly IProductCategoryRepository _productCategoryRepository;

        #region [- Ctor -]
        public ProductCategoryService(IProductCategoryRepository productCategoryRepository)
        {
            _productCategoryRepository = productCategoryRepository;
        }
        #endregion

        #region [- Put() -]
        public async Task<ServiceResult<GetProductCategoryDto>> Put(PutProductCategoryDto putProductCategoryDto)
        {
            if (putProductCategoryDto is null)
            {
                return ServiceResult<GetProductCategoryDto>.BadRequest("Category data was not provided.");
            }

            if (putProductCategoryDto.Id <= 0 )
            {
                return ServiceResult<GetProductCategoryDto>.BadRequest("Category ID or name is invalid.");
            }

            var productCategory = await _productCategoryRepository.SelectProductCategoryById(putProductCategoryDto.Id);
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

        #region [- Delete() -]
        public async Task<ServiceResult<GetProductCategoryDto>> Delete(int id)
        {
            if (id <= 0)
            {
                return ServiceResult<GetProductCategoryDto>.BadRequest("The category ID is invalid.");
            }

            var productCategory = await _productCategoryRepository.SelectProductCategoryById(id);
            if (productCategory is null)
            {
                return ServiceResult<GetProductCategoryDto>.NotFound("Category was not found.");
            }

            if (await _productCategoryRepository.HasProducts(id))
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

        #region [- Post() -]
        public async Task<ServiceResult<GetProductCategoryDto>> Post(PostProductCategoryDto postProductCategoryDto)
        {
            if (postProductCategoryDto is null)
            {
                return ServiceResult<GetProductCategoryDto>.BadRequest("Category data was not provided.");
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

        #region [- GetProductCategoryById() -]
        public async Task<ServiceResult<GetProductCategoryDto?>> GetProductCategoryById(int id)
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
