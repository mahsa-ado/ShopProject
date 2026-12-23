
using ShopProject.Domain.Entities.Payments;
using ShopProject.Domain.Enums;

namespace ShopProject.Domain.Services.Contracts
{
    public interface IPaymentRepository
    {
        #region [- InsertPayment() -]

        Task InsertPayment(Payment payment);

        #endregion

        #region [- UpdatePaymentStatus() -]

        Task UpdatePaymentStatus(Payment payment);

        #endregion

        #region [- SelectPaymentById() -]
        public Task<Payment> SelectPaymentById(int id);

        #endregion

        #region [- SelectPaymentByUserId() -]

        Task<List<Payment>> SelectPaymentByUserId(int userId);

        #endregion

        #region [- SelectPaymentsByOrderId() -]
        Task<List<Payment>> SelectPaymentsByOrderId(int orderId);

        #endregion

        #region [- SelectAllPayments() -]

        Task<List<Payment>> SelectAllPayments();

        #endregion
    }
}
