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
        private readonly ICurrentUserService _currentUserService;
        #region [- Ctor -]
        public ProductService(IProductRepository productRepository, ICurrentUserService currentUserService)
        {
            _productRepository = productRepository;
            _currentUserService = currentUserService;

        }
        #endregion

        #region [- Put() -]
        public async Task<ServiceResult<GetProductDto>> Put(int id,PutProductDto putProductDto)
        {
            if (putProductDto is null)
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
            //PutProductDto --> Product برای ذخیره در دیتابیس
            product.Name= putProductDto.Name;
            product.Price = putProductDto.Price;
            product.Stock = putProductDto.Stock;
            product.CategoryId = putProductDto.CategoryId;

            await _productRepository.Update(product);
            //Product --> GetProductDto برای پاسخ به کاربر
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

        #region [- Delete() -]
        public async Task<ServiceResult<GetProductDto>> Delete(DeleteProductDto deleteProductDto)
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

        #region [- Post() -]
        public async Task<ServiceResult<GetProductDto>> Post(PostProductDto postProductDto)
        {
            if (postProductDto is null)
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

        #region [- GetProductById() -]
        public async Task<ServiceResult<GetProductDto?>> GetProductById(int id)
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
