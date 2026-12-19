using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Dtos.PaymentDtos;
using ShopProject.Application.Services;

namespace ShopProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly PaymentService _paymentService;

        #region [- Ctor() -]

        public PaymentController(PaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        #endregion

        #region [- PostPayment() -]

        [HttpPost(Name = "PostPayment")]
        public async Task<IActionResult> PostPayment([FromBody] PostPaymentDto postPaymentDto)
        {
            var result = await _paymentService.PostPayment(postPaymentDto);
            return result.ToActionResult();
        }

        #endregion

        #region [- PutByStatusPayment() -]

        [HttpPut("{id:int}",Name = "PutByStatusPayment")]
        public async Task<IActionResult> PutByStatusPayment([FromRoute]int id,[FromBody] PutPaymentDto putPaymentDto)
        {
            var result = await _paymentService.PutPaymentStatus(id,putPaymentDto);
            return result.ToActionResult();
        }

        #endregion

        #region [- GetByIdPayment() -]

        [HttpGet("{id:int}", Name = "GetByIdPayment")]
        public async Task<IActionResult> GetByIdPayment(int id)
        {
            var result = await _paymentService.GetPaymentById(id);
            return result.ToActionResult();
        }

        #endregion

        #region [- GetByUserIdPayment() -]

        [HttpGet("user/{userId}", Name = "GetByUserIdPayment")]
        public async Task<IActionResult> GetByUserIdPayment(int userId)
        {
            var result = await _paymentService.GetPaymentsByUserId(userId);
            return result.ToActionResult();
        }

        #endregion

        #region [- GetAllPayment() -]

        [HttpGet(Name = "GetAllPayment")]
        public async Task<IActionResult> GetAllPayment()
        {
            var result = await _paymentService.GetAllPayments();
            return result.ToActionResult();
        }

        #endregion
    }
}