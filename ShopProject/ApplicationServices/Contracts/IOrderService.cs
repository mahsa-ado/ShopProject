using ShopProject.ApplicationServices.Common;
using ShopProject.ApplicationServices.Dtos.Orders;
using ShopProject.Domain.Enums;

namespace ShopProject.ApplicationServices.Contracts
{
    public interface IOrderService
    {
        #region [- Put() -]
        Task<ServiceResult<GetOrderDto>> Put(PutOrderDto putOrderDto);
        #endregion

        #region [- Post() -]
        Task<ServiceResult<GetOrderDto>> Post(PostOrderDto postOrderDto);
        #endregion

        #region [- Delete() -]
        Task<ServiceResult<GetOrderDto>> Delete(int id);
        #endregion

        #region [- GetOrderById() -]
        Task<ServiceResult<GetOrderDto?>> GetOrderById(int id);
        #endregion

        #region [- GetAllOrders() -]
        Task<ServiceResult<List<GetOrderDto>>> GetAllOrders();
        #endregion

        #region [- GetOrdersByUserId() -]
        Task<ServiceResult<List<GetOrderDto>>> GetOrdersByUserId(int userId);
        #endregion

        #region [- GetOrdersByStatus() -]
        Task<ServiceResult<List<GetOrderDto>>> GetOrdersByStatus(OrderStatus status);
        #endregion
    }
}
