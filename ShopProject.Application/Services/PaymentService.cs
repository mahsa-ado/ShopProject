using ShopProject.Application.Common; // یا namespace مربوط به ServiceResult
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.OrderDtos;
using ShopProject.Application.Dtos.PaymentDtos;
using ShopProject.Application.Security;
using ShopProject.Domain.Entities.Orders;
using ShopProject.Domain.Entities.Payments;
using ShopProject.Domain.Entities.Users;
using ShopProject.Domain.Enums;
using ShopProject.Domain.Repositories;
using ShopProject.Domain.Services.Contracts;

namespace ShopProject.Application.Services
{
    public class PaymentService:IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly ICurrentUserService _currentUserService;

        #region [- Ctor() -]
        public PaymentService(IPaymentRepository paymentRepository, ICurrentUserService currentUserService ,IOrderRepository orderRepository )
        {
            _paymentRepository = paymentRepository;
            _currentUserService = currentUserService;
            _orderRepository = orderRepository;
        }

        #endregion

        #region [- PostPayment() -]

        public async Task<ServiceResult<GetPaymentDto>> PostPayment(PostPaymentDto postPaymentDto)
        {
            if (postPaymentDto is null)
            {
                return ServiceResult<GetPaymentDto>.BadRequest(
                    "Payment data was not provided.");
            }

            if (postPaymentDto.OrderId <= 0 ||postPaymentDto.Amount <= 0)
            {
                return ServiceResult<GetPaymentDto>.BadRequest(
                    "Order ID or amount is invalid.");
            }
            var order = await _orderRepository.SelectOrderById(postPaymentDto.OrderId);

            if (order is null)
            {
                return ServiceResult<GetPaymentDto>.NotFound(
                    "Order was not found.");
            }

            if (!_currentUserService.CanAccess(order.UserId))
            {
                return ServiceResult<GetPaymentDto>.Forbidden(
                    "You are not allowed to access this order.");
            }
            //check status

            if (order.Status==OrderStatus.Cancelled)
            {
                return ServiceResult<GetPaymentDto>.BadRequest("A cancelled order cannot be paid.");       
            }
            var existingPayments= await _paymentRepository.SelectPaymentsByOrderId(order.Id);
            if (existingPayments.Any(payment => payment.Status == PaymentStatus.Paid))
            {
                return ServiceResult<GetPaymentDto>.BadRequest("This order has already been paid");
            }
            if (existingPayments.Any(payment => payment.Status == PaymentStatus.Pending))
            {
                return ServiceResult<GetPaymentDto>
                    .BadRequest("A payment for this order is already pending.");
            }


            //  Mapping DTO + Order to Payment
            var payment = new Payment
            {
                OrderId = order.Id,
                Amount = order.TotalPrice,
                Status = PaymentStatus.Pending,
                PaymentDate = DateTime.UtcNow
            };

            await _paymentRepository.InsertPayment(payment);

            var paymentDto = new GetPaymentDto
            {
                Id = payment.Id,
                OrderId = payment.OrderId,
                Amount = payment.Amount,
                Status = payment.Status,
                PaymentDate = payment.PaymentDate
            };

            return ServiceResult<GetPaymentDto>.Success(paymentDto);
        }


        #endregion
        // در پروژه واقعی توسط درگاه پرداخت مشخص میشود
        #region [- PutPaymentStatus() -]
        public async Task<ServiceResult<GetPaymentDto>> PutPaymentStatus(int id,PutPaymentDto putPaymentDto)
        {
            if (putPaymentDto is null)
            {
                return ServiceResult<GetPaymentDto>.BadRequest("Payment update data was not provided.");
            }

            if (!_currentUserService.IsAdmin)
            {
                return ServiceResult<GetPaymentDto>.Forbidden(
                    "Only administrators can change payment status.");
            }

            var payment = await _paymentRepository.SelectPaymentById(id);
            if (payment is null)
            {
                return ServiceResult<GetPaymentDto>.NotFound("Payment was not found.");
            }

            payment.Status = putPaymentDto.Status;

            await _paymentRepository.UpdatePaymentStatus(payment);

            var paymentDto = new GetPaymentDto
            {
                Id = payment.Id,
                OrderId = payment.OrderId,
                Amount = payment.Amount,
                Status = payment.Status,
                PaymentDate = payment.PaymentDate
            };

            return ServiceResult<GetPaymentDto>.Success(paymentDto);
        }

        #endregion

        #region [- GetPaymentById() -]

        public async Task<ServiceResult<GetPaymentDto>> GetPaymentById(int id)
        {
            if (id <= 0)
            {
                return ServiceResult<GetPaymentDto>.BadRequest("Payment ID is invalid.");
            }
            var payment = await _paymentRepository.SelectPaymentById(id);

            if (payment is null)
            {
                return ServiceResult<GetPaymentDto>.NotFound("Payment was not found.");
            }

            var order = await _orderRepository.SelectOrderById(payment.OrderId);

            if (order is null)
            {
                return ServiceResult<GetPaymentDto>.NotFound(
                    "Order was not found.");
            }

            //  Authorization
            if (!_currentUserService.CanAccess(order.UserId))
            {
                return ServiceResult<GetPaymentDto>.Forbidden(
                    "Only admin or owner can access this payment.");
            }
            var paymentDto = new GetPaymentDto
            {
                Id = payment.Id,
                OrderId = payment.OrderId,
                Amount = payment.Amount,
                Status = payment.Status,
                PaymentDate = payment.PaymentDate
            };

            return ServiceResult<GetPaymentDto>.Success(paymentDto);
        }

        #endregion

        #region [- GetPaymentsByUserId() -]
        public async Task<ServiceResult<List<GetPaymentDto>>> GetPaymentsByUserId(int userId)
        {
            if (userId <= 0)
            {
                return ServiceResult<List<GetPaymentDto>>.BadRequest("User ID is invalid.");
            }
            var paymentList= new List<GetPaymentDto>();
            var payments = await _paymentRepository.SelectPaymentByUserId(userId);

            if (!_currentUserService.CanAccess(userId))
            {
                return ServiceResult<List<GetPaymentDto>>.Forbidden("Only admin or owner can access this payment.");
            }
            foreach (var payment in payments)
            {
                var paymentDtos =new GetPaymentDto
                {
                    Id = payment.Id,
                    OrderId = payment.OrderId,
                    Amount = payment.Amount,
                    Status = payment.Status,
                    PaymentDate = payment.PaymentDate
                };
                paymentList.Add(paymentDtos);
            }

            return ServiceResult<List<GetPaymentDto>>.Success(paymentList);
        }

        #endregion

        #region [- GetAllPayments() -]

        public async Task<ServiceResult<List<GetPaymentDto>>> GetAllPayments()
        {
            var paymentList= new List<GetPaymentDto>();
            var payments = await _paymentRepository.SelectAllPayments();
            if (!_currentUserService.IsAdmin)
            {
                return ServiceResult<List<GetPaymentDto>>.Forbidden("Only admin  can access all payments.");
            }

            foreach ( var payment in payments )
            {
                var paymentDtos = new GetPaymentDto
                {
                    Id = payment.Id,
                    OrderId = payment.OrderId,
                    Amount = payment.Amount,
                    Status = payment.Status,
                    PaymentDate = payment.PaymentDate
                };
                paymentList.Add(paymentDtos);

            }
           
            return ServiceResult<List<GetPaymentDto>>.Success(paymentList);
        }

        #endregion
    }
}