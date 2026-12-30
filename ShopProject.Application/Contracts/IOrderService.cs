using ShopProject.Application.Common;
using ShopProject.Application.Dtos.OrderDtos;
using ShopProject.Domain.Enums;

namespace ShopProject.Application.Contracts
{
    public interface IOrderService
    {
        #region [- PutOrder() -]
        Task<ServiceResult<GetOrderDto>> PutOrder(int id,PutOrderDto putOrderDto);
        #endregion

        #region [- PostOrder() -]
        Task<ServiceResult<GetOrderDto>> PostOrder(PostOrderDto postOrderDto);
        #endregion

        #region [- DeleteOrder() -]
        Task<ServiceResult<GetOrderDto>> DeleteOrder(DeleteOrderDto deleteOrderDto);
        #endregion

        #region [- GetByIdOrder() -]
        Task<ServiceResult<GetOrderDto?>> GetByIdOrder(int id);
        #endregion

        #region [- GetAllOrders() -]
        Task<ServiceResult<List<GetOrderDto>>> GetAllOrders();
        #endregion

        #region [- GetByUserIdOrders() -]
        Task<ServiceResult<List<GetOrderDto>>> GetByUserIdOrders(int userId);
        #endregion

        #region [- GetByStatusOrders() -]
        Task<ServiceResult<List<GetOrderDto>>> GetByStatusOrders(OrderStatus status);
        #endregion
    }
}
