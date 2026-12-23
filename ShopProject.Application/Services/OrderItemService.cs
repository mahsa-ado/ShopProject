using ShopProject.Application.Common;
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.OrderItemDtos;
using ShopProject.Application.Security;
using ShopProject.Domain.Repositories;

namespace ShopProject.Application.Services
{
    public class OrderItemService : IOrderItemService
    {
        private readonly IOrderItemRepository _orderItemRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly ICurrentUserService _currentUserService;

        public OrderItemService(
            IOrderItemRepository orderItemRepository,
            IOrderRepository orderRepository,
            ICurrentUserService currentUserService)
        {
            _orderItemRepository = orderItemRepository;
            _orderRepository = orderRepository;
            _currentUserService = currentUserService;
        }

        public Task<ServiceResult<GetOrderItemDto>> Post(PostOrderItemDto postOrderItemDto)
        {
            return Task.FromResult(ServiceResult<GetOrderItemDto>.Forbidden(
                "Order items are created from the shopping cart during checkout."));
        }

        public Task<ServiceResult<GetOrderItemDto>> Put(int id, PutOrderItemDto putOrderItemDto)
        {
            return Task.FromResult(ServiceResult<GetOrderItemDto>.Forbidden(
                "Order items cannot be edited after checkout."));
        }

        public Task<ServiceResult<GetOrderItemDto>> Delete(DeleteOrderItemDto deleteOrderItemDto)
        {
            return Task.FromResult(ServiceResult<GetOrderItemDto>.Forbidden(
                "Order items cannot be deleted after checkout; cancel the pending order instead."));
        }

        public async Task<ServiceResult<GetOrderItemDto?>> GetOrderItemById(int id)
        {
            if (id <= 0)
            {
                return ServiceResult<GetOrderItemDto?>.BadRequest("The order item ID is invalid.");
            }

            var orderItem = await _orderItemRepository.SelectOrderItemById(id);
            if (orderItem is null)
            {
                return ServiceResult<GetOrderItemDto?>.NotFound("Order item was not found.");
            }

            var order = await _orderRepository.SelectOrderById(orderItem.OrderId);
            if (order is null)
            {
                return ServiceResult<GetOrderItemDto?>.NotFound("Order was not found.");
            }

            if (!_currentUserService.CanAccess(order.UserId))
            {
                return ServiceResult<GetOrderItemDto?>.Forbidden(
                    "You are not allowed to access this order item.");
            }

            return ServiceResult<GetOrderItemDto?>.Success(ToDto(orderItem));
        }

        public async Task<ServiceResult<List<GetOrderItemDto>>> GetAllOrderItems()
        {
            if (!_currentUserService.IsAdmin)
            {
                return ServiceResult<List<GetOrderItemDto>>.Forbidden(
                    "Only administrators can access all order items.");
            }

            var orderItems = await _orderItemRepository.SelectAllOrderItems();
            return ServiceResult<List<GetOrderItemDto>>.Success(orderItems.Select(ToDto).ToList());
        }

        public async Task<ServiceResult<List<GetOrderItemDto>>> GetOrderItemsByOrderId(int orderId)
        {
            if (orderId <= 0)
            {
                return ServiceResult<List<GetOrderItemDto>>.BadRequest("The order ID is invalid.");
            }

            var order = await _orderRepository.SelectOrderById(orderId);
            if (order is null)
            {
                return ServiceResult<List<GetOrderItemDto>>.NotFound("Order was not found.");
            }

            if (!_currentUserService.CanAccess(order.UserId))
            {
                return ServiceResult<List<GetOrderItemDto>>.Forbidden(
                    "You are not allowed to access this order.");
            }

            var orderItems = await _orderItemRepository.SelectOrderItemsByOrderId(orderId);
            return ServiceResult<List<GetOrderItemDto>>.Success(orderItems.Select(ToDto).ToList());
        }

        private static GetOrderItemDto ToDto(Domain.Entities.Orders.OrderItem orderItem)
        {
            return new GetOrderItemDto
            {
                Id = orderItem.Id,
                OrderId = orderItem.OrderId,
                ProductId = orderItem.ProductId,
                UnitPrice = orderItem.UnitPrice,
                Quantity = orderItem.Quantity
            };
        }
    }
}
