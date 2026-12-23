using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.CartItemDtos;

namespace ShopProject.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CartItemController : ControllerBase
    {
        private readonly ICartItemService _cartItemService;

        #region [- Ctor -]
        public CartItemController(ICartItemService cartItemService)
        {
            _cartItemService = cartItemService;
        }
        #endregion

        #region [- PostCartItem() -]
        [HttpPost(Name = "PostCartItem")]
        public async Task<IActionResult> PostCartItem(
            [FromBody] PostCartItemDto postCartItemDto)
        {
            var result = await _cartItemService.PostCartItem(postCartItemDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- PutCartItem() -]
        [HttpPut("{id:int}",Name = "PutCartItem")]
        public async Task<IActionResult> PutCartItem( [FromRoute]int id,[FromBody] PutCartItemDto putCartItemDto)
        {
            var result = await _cartItemService.PutCartItem(id,putCartItemDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- DeleteCartItem() -]
        [HttpDelete("{id:int}", Name = "DeleteCartItem")]
        public async Task<IActionResult> DeleteCartItem([FromRoute]int id)
        {
            var deleteCartItemDto = new DeleteCartItemDto
            {
                Id = id
            };

            var result = await _cartItemService.DeleteCartItem(deleteCartItemDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- IncreaseQuantityOfCartItem() -]
        [HttpPatch("{cartItemId:int}/increase", Name = "IncreaseCartItemQuantity")]
        public async Task<IActionResult> IncreaseQuantityOfCartItem(int cartItemId,[FromBody] int amount)
        {
            var result = await _cartItemService.IncreaseQuantity(cartItemId, amount);
            return result.ToActionResult();
        }
        #endregion

        #region [- DecreaseQuantityOfCartItem() -]
        [HttpPatch("{cartItemId:int}/decrease", Name = "DecreaseQuantityOfCartItem")]
        public async Task<IActionResult> DecreaseQuantityOfCartItem(int cartItemId,[FromBody] int amount)
        {
            var result = await _cartItemService.DecreaseQuantity(cartItemId, amount);
            return result.ToActionResult();
        }
        #endregion

        #region [- SetQuantityOfCartItem() -]
        [HttpPut("{cartItemId:int}/quantity", Name = "SetQuantityOfCartItem")]
        public async Task<IActionResult> SetQuantityOfCartItem([FromRoute]int cartItemId,[FromBody] int quantity)
        {
            var result = await _cartItemService.SetQuantity(cartItemId, quantity);
            return result.ToActionResult();
        }
        #endregion
    }
}
