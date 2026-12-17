using Microsoft.EntityFrameworkCore;
using ShopProject.Domain.Entities.Orders;
using ShopProject.Domain.Repositories;

namespace ShopProject.Infrastructure.Persistence.Repositories
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly ProjectDbContext _projectDbContext;

        #region [- Ctor() -]
        public OrderItemRepository(ProjectDbContext projectDbContext)
        {
            _projectDbContext = projectDbContext;
        }
        #endregion

        #region [- Insert() -]
        public async Task Insert(OrderItem orderItem)
        {
            try
            {
                await _projectDbContext.OrderItems.AddAsync(orderItem);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- Update() -]
        public async Task Update(OrderItem orderItem)
        {
            try
            {
                _projectDbContext.OrderItems.Update(orderItem);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- Delete() -]
        public async Task Delete(OrderItem orderItem)
        {
            try
            {
                _projectDbContext.OrderItems.Remove(orderItem);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectOrderItemById() -]
        public async Task<OrderItem?> SelectOrderItemById(int id)
        {
            try
            {
                return await _projectDbContext.OrderItems
                    .AsNoTracking()
                    .FirstOrDefaultAsync(orderItem => orderItem.Id == id);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectAllOrderItems() -]
        public async Task<List<OrderItem>> SelectAllOrderItems()
        {
            try
            {
                return await _projectDbContext.OrderItems
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectOrderItemsByOrderId() -]
        public async Task<List<OrderItem>> SelectOrderItemsByOrderId(int orderId)
        {
            try
            {
                return await _projectDbContext.OrderItems
                    .AsNoTracking()
                    .Where(orderItem => orderItem.OrderId == orderId)
                    .ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectOrderItemByOrderIdAndProductId() -]
        public async Task<OrderItem?> SelectOrderItemByOrderIdAndProductId(int orderId, int productId)
        {
            try
            {
                return await _projectDbContext.OrderItems
                    .AsNoTracking()
                    .FirstOrDefaultAsync(orderItem =>
                        orderItem.OrderId == orderId &&
                        orderItem.ProductId == productId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
