using ShopProject.Application.Common;
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.OrderDtos;
using ShopProject.Application.Dtos.ProductDtos;
using ShopProject.Application.Security;
using ShopProject.Domain.Entities.Products;
using ShopProject.Domain.Repositories;

namespace ShopProject.Application.Services
{
    public class ProductService:IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IProductCategoryRepository _productCategoryRepository;
        private readonly ICurrentUserService _currentUserService;
        #region [- Ctor -]
        public ProductService(IProductRepository productRepository,
            ICurrentUserService currentUserService,
            IProductCategoryRepository productCategoryRepository    )
        {
            _productRepository = productRepository;
            _currentUserService = currentUserService;
            _productCategoryRepository = productCategoryRepository;
        }
        #endregion

        #region [- PutProduct() -]
        public async Task<ServiceResult<GetProductDto>> PutProduct(int id,PutProductDto putProductDto)
        {
            if (putProductDto is null||putProductDto.Price<=0||putProductDto.Stock<=0)
            {
                return ServiceResult<GetProductDto>.BadRequest("Product data was not provided.");
            }

            if (id<=0)
            {
                return ServiceResult<GetProductDto>.NotFound("Product data was not provided.");
            }

            if(!_currentUserService.IsAdmin)
            {
                return ServiceResult<GetProductDto>.Forbidden(" just admin can access to edit this product.");
            }

            var product = await _productRepository.SelectProductById(id);
            if (product is null)
            {
                return ServiceResult<GetProductDto>.NotFound("Product was not found.");
            }
            //PutProductDto --> Product
            product.Name= putProductDto.Name;
            product.Price = putProductDto.Price;
            product.Stock = putProductDto.Stock;
            product.CategoryId = putProductDto.CategoryId;
            // check exist category id
            var category =await _productCategoryRepository.SelectProductCategoryById(putProductDto.CategoryId);

            if (category is null)
            {
                return ServiceResult<GetProductDto>
                    .BadRequest("Category does not exist.");
            }

            await _productRepository.Update(product);
            //Product --> GetProductDto 
            var productDto = new GetProductDto
            {

                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock,
                CategoryId = product.CategoryId
            };


            return ServiceResult<GetProductDto>.Success(productDto);
        }
        #endregion

        #region [- DeleteProduct() -]
        public async Task<ServiceResult<GetProductDto>> DeleteProduct(DeleteProductDto deleteProductDto)
        {
            if (deleteProductDto.Id <= 0)
            {
                return ServiceResult<GetProductDto>.BadRequest("The product ID is invalid.");
            }
            if (!_currentUserService.IsAdmin)
            {
                return ServiceResult<GetProductDto>.Forbidden(" just admin can access to edit this product.");
            }

            var product = await _productRepository.SelectProductById(deleteProductDto.Id);
            if (product is null)
            {
                return ServiceResult<GetProductDto>.NotFound("Product was not found.");
            }
            var productDto = new GetProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock,
                CategoryId = product.CategoryId
            };
            await _productRepository.Delete(product);
            return ServiceResult<GetProductDto>.Success(productDto);
        }
        #endregion

        #region [- PostProduct() -]
        public async Task<ServiceResult<GetProductDto>> PostProduct(PostProductDto postProductDto)
        {
            if (postProductDto is null||postProductDto.Price<=0||postProductDto.Stock<=0)
            {
                return ServiceResult<GetProductDto>.BadRequest("Product data was not provided.");
            }
            if (!_currentUserService.IsAdmin)
            {
                return ServiceResult<GetProductDto>.Forbidden(" just admin can access to edit this product.");
            }
            var product = new Product
            {
                Name = postProductDto.Name,
                Price = postProductDto.Price,
                Stock = postProductDto.Stock,
                CategoryId = postProductDto.CategoryId
            };
            // check exist category id
            var category =await _productCategoryRepository.SelectProductCategoryById(postProductDto.CategoryId);

            if (category is null)
            {
                return ServiceResult<GetProductDto>
                    .BadRequest("Category does not exist.");
            }

            await _productRepository.Insert(product);

            var productDto = new GetProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock,
                CategoryId = product.CategoryId
            };

            return ServiceResult<GetProductDto>.Created(productDto);
        }
        #endregion

        #region [- GetAllProducts() -]
        public async Task<ServiceResult<List<GetProductDto?>>> GetAllProducts()
        {
            var products = await _productRepository.SelectAllProducts();
            var productList = new List<GetProductDto?>();

            foreach (var product in products)
            {
                if (product is null)
                {
                    continue;
                }

                var productDto = new GetProductDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    Stock = product.Stock,
                    CategoryId = product.CategoryId
                };

                productList.Add(productDto);
            }

            return ServiceResult<List<GetProductDto?>>.Success(productList);
        }
        #endregion

        #region [- GetByIdProduct() -]
        public async Task<ServiceResult<GetProductDto?>> GetByIdProduct(int id)
        {
            if (id <= 0)
            {
                return ServiceResult<GetProductDto?>.BadRequest("The product ID is invalid.");
            }

            var product = await _productRepository.SelectProductById(id);
        
            if (product is null)
            {
                return ServiceResult<GetProductDto?>.NotFound("Product was not found.");
            }

            var productDto = new GetProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock,
                CategoryId = product.CategoryId
            };

            return ServiceResult<GetProductDto?>.Success(productDto);
        }

       
        #endregion

    }
}
