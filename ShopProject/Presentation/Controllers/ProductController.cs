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

        #region [- Delete() -]
        [HttpDelete("{id}",Name ="DeleteProduct")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productApplicationService.Delete(id);
            return result.ToActionResult();
        }
        #endregion

        #region [- Post() -]
        [HttpPost(Name ="PostProduct")]
        public  async Task<IActionResult> Post([FromBody]PostProductDto postProductDto)
        {
            var result = await _productApplicationService.Post(postProductDto);
            return result.ToActionResult() ;
        }
        #endregion

        #region [- GetAllProducts() -]
        [HttpGet(Name ="GetAllProducts")]
        public async Task<IActionResult> GetAllProducts()
        {
            var result = await _productApplicationService.GetAllProducts();

            return result.ToActionResult();
        }
        #endregion

        #region [- GetProductById() -]
        [HttpGet("{id}",Name = "GetProductById")]

        public async Task<IActionResult> GetProductById(int id)
        {
            var result = await _productApplicationService.GetProductById(id);

            return result.ToActionResult();
        }
        #endregion

    }
}
