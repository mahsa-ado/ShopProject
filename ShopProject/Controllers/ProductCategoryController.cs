using Microsoft.AspNetCore.Mvc;

namespace ShopProject.Api.Controllers
{
    using ShopProject.Application.Contracts;
    using ShopProject.Application.Dtos.ProductCategoryDtos;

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
        [HttpPut(Name = "PutProductCategory")]
        public async Task<IActionResult> PutProductCategory([FromRoute]int id,[FromBody] PutProductCategoryDto putProductCategoryDto)
        {
            var result = await _productCategoryService.Put(id,putProductCategoryDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- DeleteProductCategory() -]
        [HttpDelete("{id:int}", Name = "DeleteProductCategory")]
        public async Task<IActionResult> DeleteProductCategory([FromRoute] DeleteProductCategoryDto deleteProductCategoryDto)
        {
            var result = await _productCategoryService.Delete(deleteProductCategoryDto.Id);
            return result.ToActionResult();
        }
        #endregion

        #region [- PostProductCategory() -]
        [HttpPost(Name = "PostProductCategory")]
        public async Task<IActionResult> PostProductCategory([FromBody] PostProductCategoryDto postProductCategoryDto)
        {
            var result = await _productCategoryService.Post(postProductCategoryDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- GetAllProductCategory() -]
        [HttpGet(Name = "GetAllProductCategory")]
        public async Task<IActionResult> GetAllProductCategory()
        {
            var result = await _productCategoryService.GetAllProductCategories();
            return result.ToActionResult();
        }
        #endregion

        #region [- GetByIdProductCategory() -]
        [HttpGet("{id}", Name = "GetByIdProductCategory")]
        public async Task<IActionResult> GetByIdProductCategory(int id)
        {
            var result = await _productCategoryService.GetProductCategoryById(id);
            return result.ToActionResult();
        }
        #endregion
    }
}
