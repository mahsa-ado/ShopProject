using ShopProject.Domain.Entities.Orders;

namespace ShopProject.Domain.Repositories
{
    public interface IOrderItemRepository
    {
        #region [- Insert() -]
        Task Insert(OrderItem orderItem);
        #endregion

        #region [- Update() -]
        Task Update(OrderItem orderItem);
        #endregion

        #region [- Delete() -]
        Task Delete(OrderItem orderItem);
        #endregion

        #region [- SelectOrderItemById() -]
        Task<OrderItem?> SelectOrderItemById(int id);
        #endregion

        #region [- SelectAllOrderItems() -]
        Task<List<OrderItem>> SelectAllOrderItems();
        #endregion

        #region [- SelectOrderItemsByOrderId() -]
        Task<List<OrderItem>> SelectOrderItemsByOrderId(int orderId);
        #endregion

        #region [- SelectOrderItemByOrderIdAndProductId() -]
        Task<OrderItem?> SelectOrderItemByOrderIdAndProductId(int orderId, int productId);
        #endregion
    }
}
