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

        #region [- PutPaymentStatus() -]
        Task<ServiceResult<GetPaymentDto>> PutPaymentStatus(int id, PutPaymentDto putPaymentDto);

        #endregion

        #region [- GetPaymentById() -]
        Task<ServiceResult<GetPaymentDto>> GetPaymentById(int id);

        #endregion

        #region [- GetPaymentsByUserId() -]
        Task<ServiceResult<List<GetPaymentDto>>> GetPaymentsByUserId(int userId);

        #endregion

        #region [- GetAllPayments() -]
        Task<ServiceResult<List<GetPaymentDto>>> GetAllPayments();

        #endregion    }
    }
}