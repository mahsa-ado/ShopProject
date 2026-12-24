using ShopProject.Application.Common;
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.OrderDtos;
using ShopProject.Application.Security;
using ShopProject.Domain.Entities.Orders;
using ShopProject.Domain.Entities.Products;
using ShopProject.Domain.Entities.ShoppingCarts;
using ShopProject.Domain.Enums;
using ShopProject.Domain.Repositories;
using ShopProject.Domain.Services.Contracts;

namespace ShopProject.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IShoppingCartRepository _shoppingCartRepository;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly IOrderItemRepository _orderItemRepository;
        private readonly IProductRepository _productRepository;
        private readonly ITransactionalExecutor _transactionalExecutor;
        private readonly IPaymentRepository _paymentRepository;


        #region [- Ctor -]
        public OrderService(
            IOrderRepository orderRepository,
            ICurrentUserService currentUserService,
            IShoppingCartRepository shoppingCartRepository,
            ICartItemRepository cartItemRepository,
            IOrderItemRepository orderItemRepository,
            IProductRepository productRepository,
            ITransactionalExecutor transactionalExecutor,
            IPaymentRepository paymentRepository)
        {
            _orderRepository = orderRepository;
            _currentUserService = currentUserService;
            _shoppingCartRepository = shoppingCartRepository;
            _cartItemRepository = cartItemRepository;
            _orderItemRepository = orderItemRepository;
            _productRepository = productRepository;
            _transactionalExecutor = transactionalExecutor;
            _paymentRepository = paymentRepository;
        }
        #endregion

        #region [- Put() -]
        public async Task<ServiceResult<GetOrderDto>> Put(int id, PutOrderDto putOrderDto)
        {
            if (putOrderDto is null || id <= 0)
            {
                return ServiceResult<GetOrderDto>
                    .BadRequest("Order data was not provided.");
            }
            var order = await _orderRepository.SelectOrderById(id);
            if (order is null)
            {
                return ServiceResult<GetOrderDto>
                    .BadRequest("Order  was not provided");
            }

            if (!_currentUserService.IsAdmin)
            {
                return ServiceResult<GetOrderDto>.Forbidden("Only administrators can update an order.");
            }
            
            //change status
            var isAllowedTransition =
                (order.Status == OrderStatus.Processing &&(putOrderDto.Status == OrderStatus.Shipped ||putOrderDto.Status == OrderStatus.Cancelled)) ||
                (order.Status == OrderStatus.Shipped && putOrderDto.Status == OrderStatus.Delivered);

            if (!isAllowedTransition)
            {
                return ServiceResult<GetOrderDto>
                    .BadRequest("The requested order status transition is not allowed.");
            }

            order.Status = putOrderDto.Status;
         
            await _orderRepository.Update(order);

            //  Entity to DTO 
            return ServiceResult<GetOrderDto>.Success(ToDto(order));
        }
        #endregion

        #region [- Post() -]
        public async Task<ServiceResult<GetOrderDto>> Post(PostOrderDto postOrderDto)
        {
            if (postOrderDto is null)
            {
                return ServiceResult<GetOrderDto>.BadRequest("Order data was not provided.");
            }

            if (postOrderDto.CartId <= 0)
            {
                return ServiceResult<GetOrderDto>.BadRequest("The shopping cart ID is invalid.");
            }

            var userId = _currentUserService.UserId;
            if (userId is null)
            {
                return ServiceResult<GetOrderDto>.Unauthorized("You must be logged in to check out.");
            }
            async Task<ServiceResult<GetOrderDto>> RunCheckout()
            {
                return await CheckoutCart(postOrderDto.CartId, userId.Value);
            }

            bool ShouldCommit(ServiceResult<GetOrderDto> result)
            {
                return result.IsSuccess;
            }

            return await _transactionalExecutor.ExecuteSerializableAsync(RunCheckout,ShouldCommit);

        }

        #region [- CheckoutCart() -]
        private async Task<ServiceResult<GetOrderDto>> CheckoutCart(int cartId, int userId)
        {
            var cart = await _shoppingCartRepository.SelectShoppingCartById(cartId);
            if (cart is null)
            {
                return ServiceResult<GetOrderDto>.NotFound("Shopping cart was not found.");
            }

            if (cart.UserId != userId)
            {
                return ServiceResult<GetOrderDto>.Forbidden("Only the cart owner can check out this cart.");
            }

            var cartItems = await _cartItemRepository.SelectCartItemsByCartId(cart.Id);
            if (cartItems.Count == 0)
            {
                return ServiceResult<GetOrderDto>.BadRequest("The shopping cart is empty.");
            }

            // Check every product and its stock before changing anything.
            var checkoutItems = new List<(List<CartItem> Items, Product Product, int Quantity)>();
            decimal totalPrice = 0m;

            foreach (var group in cartItems.GroupBy(item => item.ProductId))
            {
                var product = await _productRepository.SelectProductById(group.Key);
                if (product is null)
                {
                    return ServiceResult<GetOrderDto>
                        .NotFound($"Product with ID {group.Key} was not found.");
                }

                var quantity = group.Sum(item => (long)item.Quantity);
                if (quantity <= 0 || quantity > int.MaxValue || product.Stock < quantity)
                {
                    return ServiceResult<GetOrderDto>
                        .BadRequest($"There is not enough stock for product '{product.Name}'.");
                }

                totalPrice += product.Price * quantity;
                checkoutItems.Add((group.ToList(), product, (int)quantity));
            }

            var order = new Order
            {
                UserId = userId,
                TotalPrice = totalPrice,
                Status = OrderStatus.Pending
            };

            await _orderRepository.Insert(order);

            foreach (var (items, product, quantity) in checkoutItems)
            {
                foreach (var item in items)
                {
                    await _orderItemRepository.Insert(new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = product.Id,
                        UnitPrice = product.Price,
                        Quantity = item.Quantity
                    });
                }

                product.Stock -= quantity;
                await _productRepository.Update(product);

                foreach (var item in items)
                {
                    await _cartItemRepository.DeleteCartItem(item);
                }
            }

            return ServiceResult<GetOrderDto>.Created(ToDto(order));
        }
        #endregion 
        #endregion

        #region [- Delete() -]
        public async Task<ServiceResult<GetOrderDto>> Delete(DeleteOrderDto deleteOrderDto)
        {
            if (deleteOrderDto is null || deleteOrderDto.Id <= 0)
            {
                return ServiceResult<GetOrderDto>.BadRequest("The order ID is invalid.");
            }

            return await _transactionalExecutor.ExecuteSerializableAsync(async () =>
            {
                var order = await _orderRepository.SelectOrderById(deleteOrderDto.Id);
                if (order is null)
                {
                    return ServiceResult<GetOrderDto>.NotFound("Order was not found.");
                }

                if (!_currentUserService.CanAccess(order.UserId))
                {
                    return ServiceResult<GetOrderDto>.Forbidden("You are not allowed to access this order.");
                }

                if (order.Status != OrderStatus.Pending)
                {
                    return ServiceResult<GetOrderDto>
                        .BadRequest("Only a pending order can be cancelled.");
                }

                var payments = await _paymentRepository.SelectPaymentsByOrderId(order.Id);
                if (payments.Any(payment => payment.Status is PaymentStatus.Pending or PaymentStatus.Paid))
                {
                    return ServiceResult<GetOrderDto>
                        .BadRequest("An order with a pending or successful payment cannot be cancelled.");
                }

                var orderItems = await _orderItemRepository.SelectOrderItemsByOrderId(order.Id);
                foreach (var orderItem in orderItems)
                {
                    var product = await _productRepository.SelectProductById(orderItem.ProductId);
                    if (product is null)
                    {
                        return ServiceResult<GetOrderDto>
                            .NotFound($"Product with ID {orderItem.ProductId} was not found.");
                    }

                    product.Stock += orderItem.Quantity;
                    await _productRepository.Update(product);
                }

                order.Status = OrderStatus.Cancelled;
                await _orderRepository.Update(order);

                return ServiceResult<GetOrderDto>.Success(ToDto(order));
            }, result => result.IsSuccess);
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

            if (order is null)
            {
                return ServiceResult<GetOrderDto?>.NotFound("Order was not found.");
            }


            if (!_currentUserService.CanAccess(order.UserId))
            {
                return ServiceResult<GetOrderDto?>.Forbidden("You are not allowed to access this order.");
            }

            return ServiceResult<GetOrderDto?>.Success(ToDto(order));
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
            return ServiceResult<List<GetOrderDto>>
                .Success(orders.Select(ToDto).ToList());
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
            return ServiceResult<List<GetOrderDto>>
                .Success(orders.Select(ToDto).ToList());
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
            return ServiceResult<List<GetOrderDto>>
                .Success(orders.Select(ToDto).ToList());
        }
        #endregion

        #region [- ToDto() -]
        private static GetOrderDto ToDto(Order order)
        {
            return new GetOrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                TotalPrice = order.TotalPrice,
                Status = order.Status
            };
        } 
        #endregion
    }
}
