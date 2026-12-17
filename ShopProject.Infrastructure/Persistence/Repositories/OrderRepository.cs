using ShopProject.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using ShopProject.Domain.Enums;
using ShopProject.Domain.Repositories;
using ShopProject.Infrastructure.Persistence;


namespace ShopProject.Infrastructure.Persistence.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ProjectDbContext _projectDbContext;

        #region [- Ctor() -]
        public OrderRepository(ProjectDbContext projectDbContext)
        {
            _projectDbContext = projectDbContext;
        } 
        #endregion

        #region [- Insert() -]
        public async Task Insert(Order order)
        {
            try
            {
                await _projectDbContext.Orders.AddAsync(order);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- Update() -]
        public async Task Update(Order order)
        {
            try
            {
                _projectDbContext.Orders.Update(order);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- Delete() -]
        public async Task Delete(Order order)
        {
            try
            {
                _projectDbContext.Orders.Remove(order);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectOrderById() -]
        public async Task<Order?> SelectOrderById(int id)
        {
            try
            {
                return await _projectDbContext.Orders
                    .AsNoTracking()
                    .FirstOrDefaultAsync(order => order.Id == id);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectAllOrders() -]
        public async Task<List<Order>> SelectAllOrders()
        {
            try
            {
                return await _projectDbContext.Orders
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectOrdersByUserId() -]
        public async Task<List<Order>> SelectOrdersByUserId(int userId)
        {
            try
            {
                return await _projectDbContext.Orders.AsNoTracking()
                    .Where(user => user.UserId == userId)
                    .ToListAsync();

            }
            catch (Exception)
            {
                throw;
            }
        } 
        #endregion

        #region [- SelectOrdersByStatus() -]
        public async Task<List<Order>> SelectOrdersByStatus(OrderStatus status)
        {
            try
            {
                return await _projectDbContext.Orders.AsNoTracking()
                    .Where(o => o.Status == status)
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
