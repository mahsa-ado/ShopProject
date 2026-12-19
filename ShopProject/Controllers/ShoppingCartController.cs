using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.ShoppingCartDtos;

namespace ShopProject.Api.Controllers
{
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

        #region [- PutShoppingCart() -]
        [HttpPut("{id:int}",Name = "PutShoppingCart")]
        public async Task<IActionResult> PutShoppingCart([FromRoute]int id,[FromBody] PutShoppingCartDto putShoppingCartDto)
        {
            var result = await _shoppingCartService.Put(id,putShoppingCartDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- PostShoppingCart() -]
        [HttpPost(Name = "PostShoppingCart")]
        public async Task<IActionResult> PostShoppingCart([FromBody] PostShoppingCartDto postShoppingCartDto)
        {
            var result = await _shoppingCartService.Post(postShoppingCartDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- DeleteShoppingCart() -]
        [HttpDelete("{id:int}", Name = "DeleteShoppingCart")]
        public async Task<IActionResult> DeleteShoppingCart([FromRoute] DeleteShoppingCartDto deleteShoppingCartDto)
        {
            

            var result = await _shoppingCartService.Delete(deleteShoppingCartDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- GetByIdShoppingCart() -]
        [HttpGet("{id:int}", Name = "GetByIdShoppingCart")]
        public async Task<IActionResult> GetByIdShoppingCart([FromRoute]int id)
        {
            var result = await _shoppingCartService.GetShoppingCartById(id);
            return result.ToActionResult();
        }
        #endregion

        #region [- GetByOrderIdShoppingCart() -]
        [HttpGet("order/{orderId:int}", Name = "GetByOrderIdShoppingCart")]
        public async Task<IActionResult> GetByOrderIdShoppingCart([FromRoute]int orderId)
        {
            var result = await _shoppingCartService.GetShoppingCartByOrderId(orderId);
            return result.ToActionResult();
        }
        #endregion
    }
}
