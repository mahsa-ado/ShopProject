using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.OrderItemDtos;
using ShopProject.Domain.Entities.Users;

namespace ShopProject.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrderItemController : ControllerBase
    {
        private readonly IOrderItemService _orderItemService;

        #region [- Ctor() -]
        public OrderItemController(IOrderItemService orderItemService)
        {
            _orderItemService = orderItemService;
        }
        #endregion

        #region [- Post() -]
        [HttpPost(Name = "PostOrderItem")]
        public async Task<IActionResult> Post([FromBody] PostOrderItemDto postOrderItemDto)
        {
            var result = await _orderItemService.Post(postOrderItemDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- Put() -]
        [HttpPut("{id:int}", Name = "PutOrderItem")]
        public async Task<IActionResult> Put([FromRoute] int id, [FromBody] PutOrderItemDto putOrderItemDto)
        {
            var result = await _orderItemService.Put(id, putOrderItemDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- Delete() -]
        [HttpDelete("{id:int}", Name = "DeleteOrderItem")]
        public async Task<IActionResult> Delete([FromRoute] DeleteOrderItemDto deleteOrderItemDto)
        {

            var result = await _orderItemService.Delete(deleteOrderItemDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- GetOrderItemById() -]
        [HttpGet("{id:int}", Name = "GetOrderItemById")]
        public async Task<IActionResult> GetOrderItemById([FromRoute] int id)
        {
            var result = await _orderItemService.GetOrderItemById(id);
            return result.ToActionResult();
        }
        #endregion

        #region [- GetAllOrderItems() -]
        [Authorize(Roles =Role.Admin)]
        [HttpGet(Name = "GetAllOrderItems")]
        public async Task<IActionResult> GetAllOrderItems()
        {
            var result = await _orderItemService.GetAllOrderItems();
            return result.ToActionResult();
        }
        #endregion

        #region [- GetOrderItemsByOrderId() -]
        [HttpGet("order/{orderId:int}", Name = "GetOrderItemsByOrderId")]
        public async Task<IActionResult> GetOrderItemsByOrderId([FromRoute] int orderId)
        {
            var result = await _orderItemService.GetOrderItemsByOrderId(orderId);
            return result.ToActionResult();
        }
        #endregion
    }
}
