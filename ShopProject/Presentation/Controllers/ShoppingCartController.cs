using Microsoft.AspNetCore.Mvc;
using ShopProject.ApplicationServices.Contracts;
using ShopProject.ApplicationServices.Dtos.ShoppingCartDtos;

namespace ShopProject.Presentation.Controllers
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
        [HttpPut(Name = "PutShoppingCart")]
        public async Task<IActionResult> PutShoppingCart([FromBody] PutShoppingCartDto putShoppingCartDto)
        {
            var result = await _shoppingCartService.Put(putShoppingCartDto);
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
        public async Task<IActionResult> DeleteShoppingCart(int id)
        {
            var deleteShoppingCartDto = new DeleteShoppingCartDto
            {
                Id = id
            };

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
