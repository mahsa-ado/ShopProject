using ShopProject.Application.Common; // یا namespace مربوط به ServiceResult
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.PaymentDtos;
using ShopProject.Application.Security;
using ShopProject.Domain.Entities.Orders;
using ShopProject.Domain.Entities.Payments;
using ShopProject.Domain.Enums;
using ShopProject.Domain.Repositories;
using ShopProject.Domain.Services.Contracts;

namespace ShopProject.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ITransactionalExecutor _transactionalExecutor;

        #region [- Ctor() -]
        public PaymentService(
            IPaymentRepository paymentRepository,
            ICurrentUserService currentUserService,
            IOrderRepository orderRepository,
            ITransactionalExecutor transactionalExecutor)
        {
            _paymentRepository = paymentRepository;
            _currentUserService = currentUserService;
            _orderRepository = orderRepository;
            _transactionalExecutor = transactionalExecutor;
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

            if (postPaymentDto.OrderId <= 0)
            {
                return ServiceResult<GetPaymentDto>.BadRequest(
                    "Order ID is invalid.");
            }
            return await _transactionalExecutor.ExecuteSerializableAsync(
                async () =>
                {
                    var order = await _orderRepository
                        .SelectOrderById(postPaymentDto.OrderId);

                    if (order is null)
                    {
                        return ServiceResult<GetPaymentDto>.NotFound("Order was not found.");
                    }

                    if (!_currentUserService.CanAccess(order.UserId))
                    {
                        return ServiceResult<GetPaymentDto>
                            .Forbidden("You are not allowed to access this order.");
                    }

                    if (order.Status != OrderStatus.Pending)
                    {
                        return ServiceResult<GetPaymentDto>
                            .BadRequest("Only a pending order can be paid.");
                    }

                    var payments = await _paymentRepository.SelectPaymentsByOrderId(order.Id);
                    if (payments.Any(payment => payment.Status == PaymentStatus.Paid))
                    {
                        return ServiceResult<GetPaymentDto>
                            .BadRequest("This order has already been paid.");
                    }

                    if (payments.Any(payment => payment.Status == PaymentStatus.Pending))
                    {
                        return ServiceResult<GetPaymentDto>
                            .BadRequest("A payment for this order is already pending.");
                    }

                    var payment = new Payment
                    {
                        OrderId = order.Id,
                        UserId = order.UserId,
                        Amount = order.TotalPrice,
                        Status = PaymentStatus.Pending,
                        PaymentDate = DateTime.UtcNow
                    };

                    await _paymentRepository.Insert(payment);

                    return ServiceResult<GetPaymentDto>.Created(ToDto(payment));
                },
                result => result.IsSuccess);
        }


        #endregion
        // در پروژه واقعی توسط درگاه پرداخت مشخص میشود
        #region [- PutStatusPayment() -]
        public async Task<ServiceResult<GetPaymentDto>> PutStatusPayment(int id, PutPaymentDto putPaymentDto)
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

            if (id <= 0 || putPaymentDto.Status is not (PaymentStatus.Paid or PaymentStatus.Failed))
            {
                return ServiceResult<GetPaymentDto>.BadRequest("Payment ID or status is invalid.");
            }

            return await _transactionalExecutor.ExecuteSerializableAsync(async () =>
            {
                var payment = await _paymentRepository.SelectPaymentById(id);
                if (payment is null)
                {
                    return ServiceResult<GetPaymentDto>.NotFound("Payment was not found.");
                }

                if (payment.Status != PaymentStatus.Pending)
                {
                    return ServiceResult<GetPaymentDto>
                        .BadRequest("Only a pending payment can receive a final status.");
                }

                var order = await _orderRepository.SelectOrderById(payment.OrderId);
                if (order is null)
                {
                    return ServiceResult<GetPaymentDto>.NotFound("Order was not found.");
                }

                if (putPaymentDto.Status == PaymentStatus.Paid)
                {
                    if (order.Status != OrderStatus.Pending)
                    {
                        return ServiceResult<GetPaymentDto>
                            .BadRequest("Only a pending order can be marked as paid.");
                    }

                    order.Status = OrderStatus.Processing;
                    await _orderRepository.Update(order);
                }

                payment.Status = putPaymentDto.Status;
                await _paymentRepository.Update(payment);

                return ServiceResult<GetPaymentDto>.Success(ToDto(payment));
            },
                result => result.IsSuccess);

        }

        #endregion

        #region [- GetByIdPayment() -]

        public async Task<ServiceResult<GetPaymentDto>> GetByIdPayment(int id)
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
            return ServiceResult<GetPaymentDto>.Success(ToDto(payment));
        }

        #endregion

        #region [- GetByUserIdPayments() -]
        public async Task<ServiceResult<List<GetPaymentDto>>> GetByUserIdPayments(int userId)
        {
            if (userId <= 0)
            {
                return ServiceResult<List<GetPaymentDto>>.BadRequest("User ID is invalid.");
            }
            var payments = await _paymentRepository.SelectPaymentByUserId(userId);

            if (!_currentUserService.CanAccess(userId))
            {
                return ServiceResult<List<GetPaymentDto>>.Forbidden("Only admin or owner can access this payment.");
            }
            return ServiceResult<List<GetPaymentDto>>
                .Success(payments.Select(ToDto).ToList());
        }

        #endregion

        #region [- GetAllPayments() -]

        public async Task<ServiceResult<List<GetPaymentDto>>> GetAllPayments()
        {
            if (!_currentUserService.IsAdmin)
            {
                return ServiceResult<List<GetPaymentDto>>.Forbidden("Only admin  can access all payments.");
            }

            var payments = await _paymentRepository.SelectAllPayments();
            return ServiceResult<List<GetPaymentDto>>
                .Success(payments.Select(ToDto).ToList());
        }

        #endregion

        #region [- ToDto() -]
        private static GetPaymentDto ToDto(Payment payment)
        {
            return new GetPaymentDto
            {
                Id = payment.Id,
                OrderId = payment.OrderId,
                Amount = payment.Amount,
                Status = payment.Status,
                PaymentDate = payment.PaymentDate
            };
        } 
        #endregion
    }
}
