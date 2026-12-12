using Microsoft.AspNetCore.Mvc;
using ShopProject.ApplicationServices.Contracts;
using ShopProject.Domain.Enums;
using ShopProject.ApplicationServices.Dtos.Orders;

namespace ShopProject.Presentation.Controllers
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
        public async Task<IActionResult> Put([FromBody] PutOrderDto putOrderDto)
        {
            var result = await _orderService.Put(putOrderDto);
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
        [HttpDelete("{id:int}", Name = "DeleteOrder")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _orderService.Delete(id);
            return result.ToActionResult();
        }
        #endregion 

        #region [- GetOrderById() -]
        [HttpGet("{id:int}", Name = "GetOrderById")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var result = await _orderService.GetOrderById(id);
            return result.ToActionResult();
        }
        #endregion
        
        #region [- GetAllOrders() -]
        [HttpGet(Name = "GetAllOrders")]
        public async Task<IActionResult> GetAllOrders()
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
