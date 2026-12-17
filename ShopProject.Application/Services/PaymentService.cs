using ShopProject.Application.Common; // یا namespace مربوط به ServiceResult
using ShopProject.Application.Dtos.PaymentDtos;
using ShopProject.Domain.Entities.Payments;
using ShopProject.Domain.Enums;
using ShopProject.Domain.Services.Contracts;

namespace ShopProject.Application.Services
{
    public class PaymentService
    {
        private readonly IPaymentRepository _paymentRepository;

        #region [- Ctor() -]

        public PaymentService(IPaymentRepository paymentRepository)
        {
            _paymentRepository = paymentRepository;
        }

        #endregion

        #region [- PostPayment() -]

        public async Task<ServiceResult<GetPaymentDto>> PostPayment(PostPaymentDto postPaymentDto)
        {
            if (postPaymentDto is null)
            {
                return ServiceResult<GetPaymentDto>.BadRequest("Payment data was not provided.");
            }

            if (postPaymentDto.OrderId <= 0 || postPaymentDto.Amount <= 0)
            {
                return ServiceResult<GetPaymentDto>.BadRequest("Order ID or amount is invalid.");
            }

            var payment = new Payment
            {
                OrderId = postPaymentDto.OrderId,
                Amount = postPaymentDto.Amount,
                Status = PaymentStatus.Pending,
                PaymentDate =  DateTime.UtcNow 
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

        #region [- PutPaymentStatus() -]

        public async Task<ServiceResult<GetPaymentDto>> PutPaymentStatus(PutPaymentDto putPaymentDto)
        {
            if (putPaymentDto is null)
            {
                return ServiceResult<GetPaymentDto>.BadRequest("Payment update data was not provided.");
            }

            var payment = await _paymentRepository.SelectPaymentById(putPaymentDto.Id);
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

            var payments = await _paymentRepository.SelectPaymentByUserId(userId);

            var paymentDtos = payments.Select(payment => new GetPaymentDto
            {
                Id = payment.Id,
                OrderId = payment.OrderId,
                Amount = payment.Amount,
                Status = payment.Status,
                PaymentDate = payment.PaymentDate
            }).ToList();

            return ServiceResult<List<GetPaymentDto>>.Success(paymentDtos);
        }

        #endregion

        #region [- GetAllPayments() -]

        public async Task<ServiceResult<List<GetPaymentDto>>> GetAllPayments()
        {
            var paymentList= new List<GetPaymentDto>();
            var payments = await _paymentRepository.SelectAllPayments();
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