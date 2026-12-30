using ShopProject.Application.Common;
using ShopProject.Application.Dtos.PaymentDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopProject.Application.Contracts
{
    public interface IPaymentService
    {
        #region [- PostPayment()-]
        Task<ServiceResult<GetPaymentDto>> PostPayment(PostPaymentDto postPaymentDto);

        #endregion

        #region [- PutStatusPayment() -]
        Task<ServiceResult<GetPaymentDto>> PutStatusPayment(int id, PutPaymentDto putPaymentDto);

        #endregion

        #region [- GetByIdPayment() -]
        Task<ServiceResult<GetPaymentDto>> GetByIdPayment(int id);

        #endregion

        #region [- GetByUserIdPayments() -]
        Task<ServiceResult<List<GetPaymentDto>>> GetByUserIdPayments(int userId);

        #endregion

        #region [- GetAllPayments() -]
        Task<ServiceResult<List<GetPaymentDto>>> GetAllPayments();

        #endregion    }
    }
}