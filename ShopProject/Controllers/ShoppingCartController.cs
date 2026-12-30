using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.ShoppingCartDtos;
using ShopProject.Api.Extensions;


namespace ShopProject.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ShoppingCartController : ControllerBase
    {
        private readonly IShoppingCartService _shoppingCartService;

        #region [- Ctor -]
        public ShoppingCartController(IShoppingCartService shoppingCartService)
        {
            _shoppingCartService = shoppingCartService;
        }
        #endregion

        #region [- PostShoppingCart() -]
        [HttpPost(Name = "PostShoppingCart")]
        public async Task<IActionResult> PostShoppingCart()
        {
            var result = await _shoppingCartService.PostShoppingCart();
            return result.ToActionResult();
        }
        #endregion

        #region [- DeleteShoppingCart() -]
        [HttpDelete("{id:int}", Name = "DeleteShoppingCart")]
        public async Task<IActionResult> DeleteShoppingCart([FromRoute] DeleteShoppingCartDto deleteShoppingCartDto)
        {
            

            var result = await _shoppingCartService.DeleteShoppingCart(deleteShoppingCartDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- GetByIdShoppingCart() -]
        [HttpGet("{id:int}", Name = "GetByIdShoppingCart")]
        public async Task<IActionResult> GetByIdShoppingCart([FromRoute]int id)
        {
            var result = await _shoppingCartService.GetByIdShoppingCart(id);
            return result.ToActionResult();
        }
        #endregion

    }
}
