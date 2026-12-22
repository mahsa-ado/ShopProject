using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Common;
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.OrderDtos;
using ShopProject.Application.Dtos.UserDtos;
using ShopProject.Application.Security;
using ShopProject.Domain.Entities.Orders;
using ShopProject.Domain.Entities.Users;
using ShopProject.Domain.Enums;
using ShopProject.Domain.Repositories;

namespace ShopProject.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICurrentUserService _currentUserService;


        #region [- Ctor -]
        public OrderService(IOrderRepository orderRepository,ICurrentUserService currentUserService)
        {
            _orderRepository = orderRepository;
            _currentUserService = currentUserService;
        }
        #endregion

        #region [- Put() -]
        public async Task<ServiceResult<GetOrderDto>> Put(int id,PutOrderDto putOrderDto)
        {
            if (putOrderDto is null)
            {
                return ServiceResult<GetOrderDto>
                    .BadRequest("Order data was not provided.");
            }
            var orders = await _orderRepository.SelectOrderById( id);
            //  DTO به Entity
            var order = new Order
            {
                TotalPrice = putOrderDto.TotalPrice,
                Status = putOrderDto.Status
            };

            if (!_currentUserService.CanAccess(order.UserId))
            {
                return ServiceResult<GetOrderDto>.Forbidden("You are not allowed to access this order.");
            }

            if (order is null)
            {
                return ServiceResult<GetOrderDto>
                    .BadRequest("Order  was not provided");
            }

            // ارسال Entity به Repository
            await _orderRepository.Update(order);

            // تبدیل Entity به DTO خروجی
            var orderDto = new GetOrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                TotalPrice = order.TotalPrice,
                Status = order.Status
            };

            return ServiceResult<GetOrderDto>.Success(orderDto);
        }
        #endregion

        #region [- Post() -]
        public async Task<ServiceResult<GetOrderDto>> Post(PostOrderDto postOrderDto)
        {

            if (postOrderDto is null)
            {
                return ServiceResult<GetOrderDto>.BadRequest("Order data was not provided.");
            }

            var order = new Order
            {
                TotalPrice = postOrderDto.TotalPrice,
                Status = postOrderDto.Status
            };

            await _orderRepository.Insert(order);

            var orderDto = new GetOrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                TotalPrice = order.TotalPrice,
                Status = order.Status
            };

            return ServiceResult<GetOrderDto>.Created(orderDto);
        }
        #endregion

        #region [- Delete() -]
        public async Task<ServiceResult<GetOrderDto>> Delete(DeleteOrderDto deleteOrderDto)
        {
           
            if (deleteOrderDto.Id <= 0)
            {
                return ServiceResult<GetOrderDto>.BadRequest("The order ID is invalid.");
            }

            var order = await _orderRepository.SelectOrderById(deleteOrderDto.Id);

            if (!_currentUserService.CanAccess(order.UserId))
            {
                return ServiceResult<GetOrderDto>.Forbidden("You are not allowed to access this order.");
            }

            if (order is null)
            {
                return ServiceResult<GetOrderDto>.NotFound("Order was not found.");
            }

            var orderDto = new GetOrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                TotalPrice = order.TotalPrice,
                Status = order.Status
            };

            await _orderRepository.Delete(order);

            return ServiceResult<GetOrderDto>.Success(orderDto);
        }
        #endregion

        #region [- GetOrderById() -]
        public async Task<ServiceResult<GetOrderDto?>> GetOrderById(int id)

        {

            if (id <= 0)
            {
                return ServiceResult<GetOrderDto?>.BadRequest("The order ID is invalid.");
            }

            var order = await _orderRepository.SelectOrderById(id);
            
            if (!_currentUserService.CanAccess(order.UserId))
            {
                return ServiceResult<GetOrderDto>.Forbidden("You are not allowed to access this order.");
            }

            if (order is null)
            {
                return ServiceResult<GetOrderDto?>.NotFound("Order was not found.");
            }

            var orderDto = new GetOrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                TotalPrice = order.TotalPrice,
                Status = order.Status
            };

            return ServiceResult<GetOrderDto?>.Success(orderDto);
        }
        #endregion

        #region [- GetAllOrders() -]
        public async Task<ServiceResult<List<GetOrderDto>>> GetAllOrders()
        {
            if (!_currentUserService.IsAdmin)
            {
                return ServiceResult<List<GetOrderDto>>.Forbidden("access Admin is required");
            }


            var orders = await _orderRepository.SelectAllOrders();
            var ordersList = new List<GetOrderDto>();

            foreach (var order in orders)
            {
                var orderDto = new GetOrderDto
                {
                    Id = order.Id,
                    UserId = order.UserId,
                    TotalPrice = order.TotalPrice,
                    Status = order.Status
                };

                ordersList.Add(orderDto);
            }

            return ServiceResult<List<GetOrderDto>>.Success(ordersList);
        }
        #endregion

        #region [- GetOrdersByUserId() -]
        public async Task<ServiceResult<List<GetOrderDto>>> GetOrdersByUserId(int userId)
        {
            if (userId <= 0) 
            {
                return ServiceResult<List<GetOrderDto>>
                    .BadRequest("The user ID is invalid.");
            }

            if (!_currentUserService.CanAccess(userId))
            {
                return ServiceResult<List<GetOrderDto>>.Forbidden("You are not allowed to access this order.");
            }

            var orders = await _orderRepository.SelectOrdersByUserId(userId);
            var ordersList = new List<GetOrderDto>();

            foreach (var order in orders)
            {
                var orderDto = new GetOrderDto
                {
                    Id = order.Id,
                    UserId = order.UserId,
                    TotalPrice = order.TotalPrice,
                    Status = order.Status
                };

                ordersList.Add(orderDto);
            }

            return ServiceResult<List<GetOrderDto>>.Success(ordersList);
        }
        #endregion

        #region [- GetOrdersByStatus() -]
        public async Task<ServiceResult<List<GetOrderDto>>> GetOrdersByStatus(OrderStatus status)
        {
            if (!_currentUserService.IsAdmin)
            {
                return ServiceResult<List<GetOrderDto>>.Forbidden("access Admin is required");
            }

            if (!Enum.IsDefined(typeof(OrderStatus), status))
            {
                return ServiceResult<List<GetOrderDto>>
                    .BadRequest("The order status is invalid.");
            }

            var orders = await _orderRepository.SelectOrdersByStatus(status);
            var ordersList = new List<GetOrderDto>();

            foreach (var order in orders)
            {
                var orderDto = new GetOrderDto
                {
                    Id = order.Id,
                    UserId = order.UserId,
                    TotalPrice = order.TotalPrice,
                    Status = order.Status
                };

                ordersList.Add(orderDto);
            }

            return ServiceResult<List<GetOrderDto>>.Success(ordersList);
        }
        #endregion
    }
}
