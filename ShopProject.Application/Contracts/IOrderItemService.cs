using ShopProject.Application.Common;
using ShopProject.Application.Dtos.OrderItemDtos;

namespace ShopProject.Application.Contracts
{
    public interface IOrderItemService
    {
        #region [- GetByIdOrderItem() -]
        Task<ServiceResult<GetOrderItemDto?>> GetByIdOrderItem(int id);
        #endregion

        #region [- GetAllOrderItems() -]
        Task<ServiceResult<List<GetOrderItemDto>>> GetAllOrderItems();
        #endregion

        #region [- GetByOrderIdOrderItems() -]
        Task<ServiceResult<List<GetOrderItemDto>>> GetByOrderIdOrderItems(int orderId);
        #endregion
    }
}
