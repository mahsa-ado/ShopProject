using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Contracts;
using ShopProject.Domain.Enums;
using ShopProject.Application.Dtos.OrderDtos;

namespace ShopProject.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        #region [- Ctor -]
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }
        #endregion
     
        #region [- Put() -]
        [HttpPut(Name = "PutOrder")]
        public async Task<IActionResult> Put([FromRoute]int id,[FromBody] PutOrderDto putOrderDto)
        {
            var result = await _orderService.Put(id,putOrderDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- Post() -]
        [HttpPost(Name = "PostOrder")]
        public async Task<IActionResult> Post([FromBody] PostOrderDto postOrderDto)
        {
            var result = await _orderService.Post(postOrderDto);
            return result.ToActionResult();
        }
        #endregion

        #region [- Delete() -]
        [HttpDelete("{Id:int}", Name = "DeleteOrder")]
        public async Task<IActionResult> Delete([FromRoute]DeleteOrderDto deleteOrderDto)
        {
            var result = await _orderService.Delete(deleteOrderDto.Id);
            return result.ToActionResult();
        }
        #endregion 

        #region [- GetByIdOrder() -]
        [HttpGet("{id:int}", Name = "GetByIdOrder")]
        public async Task<IActionResult> GetByIdOrder(int id)
        {
            var result = await _orderService.GetOrderById(id);
            return result.ToActionResult();
        }
        #endregion
        
        #region [- GetAllOrder() -]
        [HttpGet(Name = "GetAllOrder")]
        public async Task<IActionResult> GetAllOrder()
        {
            var result = await _orderService.GetAllOrders();
            return result.ToActionResult();
        }
        #endregion   
        
        #region [- GetByUserIdOrder() -]
        [HttpGet("user/{userId:int}", Name= "GetByUserIdOrder")]

        public async Task<IActionResult > GetByUserIdOrder( int userId)
        {
            var result = await _orderService.GetOrdersByUserId(userId);
            return result.ToActionResult();
        }
        #endregion

        #region [- GetByStatusOrder() -]
        [HttpGet("status/{status}", Name = "GetByStatusOrder")]
        public async Task<IActionResult> GetByStatusOrder(OrderStatus status)
        {
            var result = await _orderService.GetOrdersByStatus(status);
            return result.ToActionResult();
        }
        #endregion

      

        
    }
}
