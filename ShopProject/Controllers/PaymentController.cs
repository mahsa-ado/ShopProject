using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.PaymentDtos;
using ShopProject.Application.Services;
using ShopProject.Domain.Entities.Users;

namespace ShopProject.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        #region [- Ctor() -]

        public PaymentController(IPaymentService paymentService)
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

        #region [- GetAllPayments() -]
        [Authorize(Roles =Role.Admin)]
        [HttpGet(Name = "GetAllPayment")]
        public async Task<IActionResult> GetAllPayments()
        {
            var result = await _paymentService.GetAllPayments();
            return result.ToActionResult();
        }

        #endregion
    }
}