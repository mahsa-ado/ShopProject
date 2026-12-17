using ShopProject.Application.Common;
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.OrderItemDtos;
using ShopProject.Domain.Entities.Orders;
using ShopProject.Domain.Entities.Products;
using ShopProject.Domain.Repositories;

namespace ShopProject.Application.Services
{
    public class OrderItemService : IOrderItemService
    {
        private readonly IOrderItemRepository _orderItemRepository;
        private readonly IProductRepository _productRepository;
        private readonly IOrderRepository _orderRepository;

        #region [- Ctor() -]
        public OrderItemService(
            IOrderItemRepository orderItemRepository,
            IOrderRepository orderRepository,
            IProductRepository productRepository)
        {
            _orderItemRepository = orderItemRepository;
            _orderRepository = orderRepository;
            _productRepository = productRepository;
        }
        #endregion

        #region [- Post() -]
        public async Task<ServiceResult<GetOrderItemDto>> Post(PostOrderItemDto postOrderItemDto)
        {
            if (postOrderItemDto is null)
                return ServiceResult<GetOrderItemDto>.BadRequest("Order item data was not provided.");

            if (postOrderItemDto.OrderId <= 0 || postOrderItemDto.ProductId <= 0 ||
                postOrderItemDto.Quantity <= 0)
                return ServiceResult<GetOrderItemDto>.BadRequest("Order item data is invalid.");

            var order = await _orderRepository.SelectOrderById(postOrderItemDto.OrderId);
            if (order is null)
                return ServiceResult<GetOrderItemDto>.NotFound("Order was not found.");

            var product = await _productRepository.SelectProductById(postOrderItemDto.ProductId);
            if (product is null)
                return ServiceResult<GetOrderItemDto>.NotFound("Product was not found.");

            if (postOrderItemDto.Quantity > product.Stock)
                return ServiceResult<GetOrderItemDto>.BadRequest("Not enough stock for this product.");

            var orderItem = new OrderItem
            {
                OrderId = postOrderItemDto.OrderId,
                ProductId = postOrderItemDto.ProductId,
                UnitPrice = product.Price,          // قیمت از دیتابیس، نه از کاربر
                Quantity = postOrderItemDto.Quantity
            };

            await _orderItemRepository.Insert(orderItem);

            var orderItemDto = new GetOrderItemDto
            {
                Id = orderItem.Id,
                OrderId = orderItem.OrderId,
                ProductId = orderItem.ProductId,
                UnitPrice = orderItem.UnitPrice,
                Quantity = orderItem.Quantity
            };

            return ServiceResult<GetOrderItemDto>.Created(orderItemDto);
        }
        #endregion

        #region [- Put() -]
        public async Task<ServiceResult<GetOrderItemDto>> Put(int id, PutOrderItemDto putOrderItemDto)
        {
            if (putOrderItemDto is null)
            {
                return ServiceResult<GetOrderItemDto>
                    .BadRequest("Order item data was not provided.");
            }

            if (id <= 0 || putOrderItemDto.Quantity <= 0)
            {
                return ServiceResult<GetOrderItemDto>
                    .BadRequest("Order item data is invalid.");
            }

            var orderItem = await _orderItemRepository.SelectOrderItemById(id);
            if (orderItem is null)
            {
                return ServiceResult<GetOrderItemDto>
                    .NotFound("Order item was not found.");
            }

            var product = await _productRepository.SelectProductById(orderItem.ProductId);
            if (product is null)
            {
                return ServiceResult<GetOrderItemDto>
                    .NotFound("Product was not found.");
            }

            if (putOrderItemDto.Quantity > product.Stock)
            {
                return ServiceResult<GetOrderItemDto>
                    .BadRequest("Not enough stock for this product.");
            }

            // فقط تعداد قابل ویرایش است؛ سفارش، محصول و قیمت ثابت می‌مانند
            orderItem.Quantity = putOrderItemDto.Quantity;

            await _orderItemRepository.Update(orderItem);

            var orderItemDto = new GetOrderItemDto
            {
                Id = orderItem.Id,
                OrderId = orderItem.OrderId,
                ProductId = orderItem.ProductId,
                UnitPrice = orderItem.UnitPrice,
                Quantity = orderItem.Quantity
            };

            return ServiceResult<GetOrderItemDto>.Success(orderItemDto);
        }
        #endregion

        #region [- Delete() -]
        public async Task<ServiceResult<GetOrderItemDto>> Delete(DeleteOrderItemDto deleteOrderItemDto)
        {
            if (deleteOrderItemDto is null || deleteOrderItemDto.Id <= 0)
            {
                return ServiceResult<GetOrderItemDto>
                    .BadRequest("The order item ID is invalid.");
            }

            var orderItem = await _orderItemRepository.SelectOrderItemById(deleteOrderItemDto.Id);
            if (orderItem is null)
            {
                return ServiceResult<GetOrderItemDto>
                    .NotFound("Order item was not found.");
            }

            var orderItemDto = new GetOrderItemDto
            {
                Id = orderItem.Id,
                OrderId = orderItem.OrderId,
                ProductId = orderItem.ProductId,
                UnitPrice = orderItem.UnitPrice,
                Quantity = orderItem.Quantity
            };

            await _orderItemRepository.Delete(orderItem);

            return ServiceResult<GetOrderItemDto>.Success(orderItemDto);
        }
        #endregion

        #region [- GetOrderItemById() -]
        public async Task<ServiceResult<GetOrderItemDto?>> GetOrderItemById(int id)
        {
            if (id <= 0)
            {
                return ServiceResult<GetOrderItemDto?>
                    .BadRequest("The order item ID is invalid.");
            }

            var orderItem = await _orderItemRepository.SelectOrderItemById(id);
            if (orderItem is null)
            {
                return ServiceResult<GetOrderItemDto?>
                    .NotFound("Order item was not found.");
            }

            var orderItemDto = new GetOrderItemDto
            {
                Id = orderItem.Id,
                OrderId = orderItem.OrderId,
                ProductId = orderItem.ProductId,
                UnitPrice = orderItem.UnitPrice,
                Quantity = orderItem.Quantity
            };

            return ServiceResult<GetOrderItemDto?>.Success(orderItemDto);
        }
        #endregion

        #region [- GetAllOrderItems() -]
        public async Task<ServiceResult<List<GetOrderItemDto>>> GetAllOrderItems()
        {
            var orderItems = await _orderItemRepository.SelectAllOrderItems();
            var orderItemsList = new List<GetOrderItemDto>();

            foreach (var orderItem in orderItems)
            {
                orderItemsList.Add(new GetOrderItemDto
                {
                    Id = orderItem.Id,
                    OrderId = orderItem.OrderId,
                    ProductId = orderItem.ProductId,
                    UnitPrice = orderItem.UnitPrice,
                    Quantity = orderItem.Quantity
                });
            }

            return ServiceResult<List<GetOrderItemDto>>.Success(orderItemsList);
        }
        #endregion

        #region [- GetOrderItemsByOrderId() -]
        public async Task<ServiceResult<List<GetOrderItemDto>>> GetOrderItemsByOrderId(int orderId)
        {
            if (orderId <= 0)
            {
                return ServiceResult<List<GetOrderItemDto>>
                    .BadRequest("The order ID is invalid.");
            }

            var order = await _orderRepository.SelectOrderById(orderId);
            if (order is null)
            {
                return ServiceResult<List<GetOrderItemDto>>
                    .NotFound("Order was not found.");
            }

            var orderItems = await _orderItemRepository.SelectOrderItemsByOrderId(orderId);
            var orderItemsList = new List<GetOrderItemDto>();

            foreach (var orderItem in orderItems)
            {
                var orderDto=new GetOrderItemDto
                {
                    Id = orderItem.Id,
                    OrderId = orderItem.OrderId,
                    ProductId = orderItem.ProductId,
                    UnitPrice = orderItem.UnitPrice,
                    Quantity = orderItem.Quantity
                };
                orderItemsList.Add(orderDto);

            }

            return ServiceResult<List<GetOrderItemDto>>.Success(orderItemsList);
        }
        #endregion

    }
}
