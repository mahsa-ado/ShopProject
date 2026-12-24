
using Microsoft.EntityFrameworkCore;
using ShopProject.Domain.Entities.Payments;
using ShopProject.Domain.Enums;
using ShopProject.Domain.Services.Contracts;
using ShopProject.Infrastructure.Persistence;

namespace ShopProject.Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly ProjectDbContext _projectDbContext;

        #region [- Ctor() -]

        public PaymentRepository(ProjectDbContext projectDbContext)
        {
            _projectDbContext = projectDbContext;
        }

        #endregion

        #region [- InsertPayment() -]

        public async Task InsertPayment(Payment payment)
        {
            try
            {
                 _projectDbContext.Payments.Add(payment);

                await _projectDbContext.SaveChangesAsync();

            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region [- UpdatePaymentStatus() -]

        public async Task UpdatePaymentStatus(Payment payment)
        {
            try
            {
                _projectDbContext.Payments.Update(payment);

                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region [- SelectPaymentById() -]

        public async Task<Payment?> SelectPaymentById(int id)
        {
            try
            {
                return await _projectDbContext.Payments
                    .AsNoTracking()
                    .Include(p => p.Order)
                    .FirstOrDefaultAsync(p => p.Id == id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion
        
        #region [- SelectPaymentByUserId() -]
        public async Task<List<Payment>> SelectPaymentByUserId(int userId)
        {
            try
            {
                return await _projectDbContext.Payments
                    .AsNoTracking()
                    .Include(p => p.Order)
                    .Where(p => p.UserId == userId)
                    .ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region [- SelectPaymentsByOrderId() -]
        public async Task<List<Payment>> SelectPaymentsByOrderId(int orderId)
        {
            try
            {
                return await _projectDbContext.Payments
                   .AsNoTracking()
                   .Include(p => p.OrderId == orderId)
                   .ToListAsync();
            }
            catch
            {
                throw;
            }

        }

        #endregion

        #region [- SelectAllPayments() -]

        public async Task<List<Payment>> SelectAllPayments()
        {
            try
            {
                return await _projectDbContext.Payments
                    .AsNoTracking()
                    .Include(p => p.Order)
                    .ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion
    }
}
