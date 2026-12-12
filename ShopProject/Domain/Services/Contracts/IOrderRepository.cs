namespace ShopProject.Domain.Services.Contracts
{
    using ShopProject.Domain.DomainModels.Orders;
    using ShopProject.Domain.Enums;

    public interface IOrderRepository
    {
        

        #region [- Insert() -]
        Task Insert(Order order);
        #endregion

        #region [- Update() -]
        Task Update(Order order);
        #endregion

        #region [- Delete() -]
        Task Delete(Order order);
        #endregion

        #region [- SelectOrderById() -]
        Task<Order?> SelectOrderById(int id);
        #endregion

        #region [- SelectAllOrders() -]
        Task<List<Order>> SelectAllOrders();
        #endregion

        #region [- SelectOrdersByUserId() -]
        Task<List<Order>> SelectOrdersByUserId(int userId);

        #endregion       

        #region [- SelectOrdersByStatus() -]
        Task<List<Order>> SelectOrdersByStatus(OrderStatus status);
        #endregion
    }
}
