using Microsoft.AspNetCore.Mvc;

namespace ShopProject.Presentation.Controllers
{
    using ShopProject.ApplicationServices.Contracts;
    using ShopProject.ApplicationServices.Dtos.ProductCategories;

    [ApiController]
    [Route("api/[controller]")]
    public class ProductCategoryController : Controller
    {
        private readonly IProductCategoryService _productCategoryService;

        #region [- Ctor() -]
        public ProductCategoryController(IProductCategoryService productCategoryService)
        {
            _productCategoryService = productCategoryService;
        }
        #endregion

        #region [- Put() -]
        [HttpPut(Name = "PutProductCategory")]
        public async Task<IActionResult> Put([FromBody] PutProductCategoryDto putProductCategoryDto)
        {
            var result = await _productCategoryService.Put(putProductCategoryDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- Delete() -]
        [HttpDelete("{id}", Name = "DeleteProductCategory")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productCategoryService.Delete(id);
            return result.ToActionResult();
        }
        #endregion

        #region [- Post() -]
        [HttpPost(Name = "PostProductCategory")]
        public async Task<IActionResult> Post([FromBody] PostProductCategoryDto postProductCategoryDto)
        {
            var result = await _productCategoryService.Post(postProductCategoryDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- GetAllProductCategories() -]
        [HttpGet(Name = "GetAllProductCategories")]
        public async Task<IActionResult> GetAllProductCategories()
        {
            var result = await _productCategoryService.GetAllProductCategories();
            return result.ToActionResult();
        }
        #endregion

        #region [- GetProductCategoryById() -]
        [HttpGet("{id}", Name = "GetProductCategoryById")]
        public async Task<IActionResult> GetProductCategoryById(int id)
        {
            var result = await _productCategoryService.GetProductCategoryById(id);
            return result.ToActionResult();
        }
        #endregion
    }
}
