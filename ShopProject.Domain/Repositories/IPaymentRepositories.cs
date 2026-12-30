
using ShopProject.Domain.Entities.Payments;
using ShopProject.Domain.Enums;

namespace ShopProject.Domain.Services.Contracts
{
    public interface IPaymentRepository
    {
        #region [- Insert() -]

        Task Insert(Payment payment);

        #endregion

        #region [- Update() -]

        Task Update(Payment payment);

        #endregion

        #region [- SelectPaymentById() -]
        Task<Payment?> SelectPaymentById(int id);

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
