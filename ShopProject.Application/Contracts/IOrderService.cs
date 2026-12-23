using ShopProject.Application.Common;
using ShopProject.Application.Dtos.OrderDtos;
using ShopProject.Domain.Enums;

namespace ShopProject.Application.Contracts
{
    public interface IOrderService
    {
        #region [- Put() -]
        Task<ServiceResult<GetOrderDto>> Put(int id,PutOrderDto putOrderDto);
        #endregion

        #region [- Post() -]
        // Checkout accepts the cart ID; the service derives the owner, total, and status.
        Task<ServiceResult<GetOrderDto>> Post(PostOrderDto postOrderDto);
        #endregion

        #region [- Delete() -]
        Task<ServiceResult<GetOrderDto>> Delete(DeleteOrderDto deleteOrderDto);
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
