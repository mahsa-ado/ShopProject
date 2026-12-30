using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Common;
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.ProductDtos;
using ShopProject.Domain.Entities.Users;

namespace ShopProject.Api.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productApplicationService;
        #region [- Ctor() -]
        public ProductController(IProductService productApplicationService)
        {
            _productApplicationService = productApplicationService;
        }
        #endregion

        #region [- PutProduct() -]
        [Authorize(Roles = Role.Admin)]
        [HttpPut("{id:int}",Name = "PutProduct")]
        public async Task<IActionResult> PutProduct([FromRoute]int id,[FromBody] PutProductDto putProductDto)
        {
            var result = await _productApplicationService.PutProduct( id,putProductDto);

            return result.ToActionResult();
        }
        #endregion

        #region [- DeleteProduct() -]
        [Authorize(Roles = Role.Admin)]
        [HttpDelete("{Id:int}",Name ="DeleteProduct")]
        public async Task<IActionResult> DeleteProduct([FromRoute]DeleteProductDto deleteProductDto)
        {
            var result = await _productApplicationService.DeleteProduct(deleteProductDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- PostProduct() -]
        [Authorize(Roles =Role.Admin)]
        [HttpPost(Name ="PostProduct")]
        public  async Task<IActionResult> PostProduct([FromBody]PostProductDto postProductDto)
        {
            var result = await _productApplicationService.PostProduct(postProductDto);
            return result.ToActionResult() ;
        }
        #endregion

        #region [- GetAllProduct() -]
        [AllowAnonymous]
        [HttpGet(Name ="GetAllProduct")]
        public async Task<IActionResult> GetAllProduct()
        {
            var result = await _productApplicationService.GetAllProducts();

            return result.ToActionResult();
        }
        #endregion

        #region [- GetByIdProduct() -]
        [AllowAnonymous]
        [HttpGet("{id:int}",Name = "GetByIdProduct")]

        public async Task<IActionResult> GetByIdProduct([FromRoute]int id)
        {
            var result = await _productApplicationService.GetByIdProduct(id);

            return result.ToActionResult();
        }
        #endregion

    }
}
