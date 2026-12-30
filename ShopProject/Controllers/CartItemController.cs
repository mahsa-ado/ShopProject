using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopProject.Api.Extensions;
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

        #region [- GetByIdCartItem() -]
        [HttpGet("{id:int}", Name = "GetByIdCartItem")]
        public async Task<IActionResult> GetByIdCartItem([FromRoute] int id)
        {
            var result = await _cartItemService.GetByIdCartItems(id);
            return result.ToActionResult();
        }
        #endregion

        #region [- GetByCartIdCartItem() -]
        [HttpGet("cart/{cartId:int}", Name = "GetByCartIdCartItem")]
        public async Task<IActionResult> GetByCartIdCartItem([FromRoute] int cartId)
        {
            var result = await _cartItemService.GetByShoppingCartIdCartItems(cartId);
            return result.ToActionResult();
        }
        #endregion

    }
}
