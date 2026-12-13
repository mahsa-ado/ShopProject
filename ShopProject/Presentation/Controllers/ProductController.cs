using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopProject.ApplicationServices.Common;
using ShopProject.ApplicationServices.Contracts;
using ShopProject.ApplicationServices.Dtos.Products;
using System.Security.Principal;

namespace ShopProject.Presentation.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ProductController : Controller
    {
        private readonly IProductService _productApplicationService;
        #region [- Ctor() -]
        public ProductController(IProductService productApplicationService)
        {
            _productApplicationService = productApplicationService;
        }
        #endregion

        #region [- PutProduct() -]
        [HttpPut(Name = "PutProduct")]
        //[Authorize(Roles="admin")]
        public async Task<IActionResult> PutProduct([FromBody] PutProductDto putProductDto)
        {
            var result = await _productApplicationService.Put(putProductDto);

            return result.ToActionResult();
        }
        #endregion

        #region [- DeleteProduct() -]
        [HttpDelete("{id}",Name ="DeleteProduct")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var result = await _productApplicationService.Delete(id);
            return result.ToActionResult();
        }
        #endregion

        #region [- PostProduct() -]
        [HttpPost(Name ="PostProduct")]
        public  async Task<IActionResult> PostProduct([FromBody]PostProductDto postProductDto)
        {
            var result = await _productApplicationService.Post(postProductDto);
            return result.ToActionResult() ;
        }
        #endregion

        #region [- GetAllProduct() -]
        [HttpGet(Name ="GetAllProduct")]
        public async Task<IActionResult> GetAllProduct()
        {
            var result = await _productApplicationService.GetAllProducts();

            return result.ToActionResult();
        }
        #endregion

        #region [- GetByIdProduct() -]
        [HttpGet("{id}",Name = "GetByIdProduct")]

        public async Task<IActionResult> GetByIdProduct(int id)
        {
            var result = await _productApplicationService.GetProductById(id);

            return result.ToActionResult();
        }
        #endregion

    }
}
