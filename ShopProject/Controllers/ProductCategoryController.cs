using Microsoft.AspNetCore.Mvc;
using ShopProject.Api.Extensions;
using Microsoft.AspNetCore.Authorization;
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.ProductCategoryDtos;
using ShopProject.Domain.Entities.Users;
namespace ShopProject.Api.Controllers
{

    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProductCategoryController : ControllerBase
    {
        private readonly IProductCategoryService _productCategoryService;

        #region [- Ctor() -]
        public ProductCategoryController(IProductCategoryService productCategoryService)
        {
            _productCategoryService = productCategoryService;
        }
        #endregion

        #region [- PutProductCategory() -]
        [Authorize(Roles =Role.Admin)]
        [HttpPut("{id:int}",Name = "PutProductCategory")]
        public async Task<IActionResult> PutProductCategory([FromRoute]int id,[FromBody] PutProductCategoryDto putProductCategoryDto)
        {
            var result = await _productCategoryService.PutProductCategory(id,putProductCategoryDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- DeleteProductCategory() -]
        [Authorize(Roles = Role.Admin)]
        [HttpDelete("{id:int}", Name = "DeleteProductCategory")]
        public async Task<IActionResult> DeleteProductCategory([FromRoute] DeleteProductCategoryDto deleteProductCategoryDto)
        {
            var result = await _productCategoryService.DeleteProductCategory(deleteProductCategoryDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- PostProductCategory() -]
        [Authorize(Roles = Role.Admin)]
        [HttpPost(Name = "PostProductCategory")]
        public async Task<IActionResult> PostProductCategory([FromBody] PostProductCategoryDto postProductCategoryDto)
        {
            var result = await _productCategoryService.PostProductCategory(postProductCategoryDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- GetAllProductCategory() -]
        [AllowAnonymous]
        [HttpGet(Name = "GetAllProductCategory")]
        public async Task<IActionResult> GetAllProductCategory()
        {
            var result = await _productCategoryService.GetAllProductCategories();
            return result.ToActionResult();
        }
        #endregion

        #region [- GetByIdProductCategory() -]
        [AllowAnonymous]
        [HttpGet("{id:int}", Name = "GetByIdProductCategory")]
        public async Task<IActionResult> GetByIdProductCategory([FromRoute]int id)
        {
            var result = await _productCategoryService.GetByIdProductCategory(id);
            return result.ToActionResult();
        }
        #endregion
    }
}
