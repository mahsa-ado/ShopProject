using ShopProject.Application.Common;
using ShopProject.Application.Dtos.OrderItemDtos;

namespace ShopProject.Application.Contracts
{
    public interface IOrderItemService
    {
        #region [- GetOrderItemById() -]
        Task<ServiceResult<GetOrderItemDto?>> GetOrderItemById(int id);
        #endregion

        #region [- GetAllOrderItems() -]
        Task<ServiceResult<List<GetOrderItemDto>>> GetAllOrderItems();
        #endregion

        #region [- GetOrderItemsByOrderId() -]
        Task<ServiceResult<List<GetOrderItemDto>>> GetOrderItemsByOrderId(int orderId);
        #endregion
    }
}
