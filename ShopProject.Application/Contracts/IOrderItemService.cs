using ShopProject.Application.Common;
using ShopProject.Application.Dtos.OrderItemDtos;

namespace ShopProject.Application.Contracts
{
    public interface IOrderItemService
    {
        #region [- Post() -]
        Task<ServiceResult<GetOrderItemDto>> Post(PostOrderItemDto postOrderItemDto);
        #endregion

        #region [- Put() -]
        Task<ServiceResult<GetOrderItemDto>> Put(int id, PutOrderItemDto putOrderItemDto);
        #endregion

        #region [- Delete() -]
        Task<ServiceResult<GetOrderItemDto>> Delete(DeleteOrderItemDto deleteOrderItemDto);
        #endregion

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
