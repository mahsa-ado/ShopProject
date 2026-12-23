using ShopProject.Application.Common;
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.OrderItemDtos;
using ShopProject.Application.Dtos.PaymentDtos;
using ShopProject.Application.Dtos.ShoppingCartDtos;
using ShopProject.Application.Dtos.UserDtos;
using ShopProject.Application.Security;
using ShopProject.Domain.Entities.Orders;
using ShopProject.Domain.Entities.ShoppingCarts;
using ShopProject.Domain.Repositories;

namespace ShopProject.Application.Services
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly IShoppingCartRepository _shoppingCartRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly ICurrentUserService _currentUserService;
        #region [- Ctor -]
        public ShoppingCartService(IShoppingCartRepository shoppingCartRepository,ICurrentUserService currentUserService,
            IOrderRepository orderRepository)
        {
            _shoppingCartRepository = shoppingCartRepository;
            _currentUserService = currentUserService;
            _orderRepository = orderRepository;
        }
        #endregion

        #region [- Post() -]
        public async Task<ServiceResult<GetShoppingCartDto>> Post()
        {
            var userId= _currentUserService .UserId;
            if (userId is null|| userId <= 0)
            {
                return ServiceResult<GetShoppingCartDto>
                    .BadRequest("user id is not valid.");
            }

            var shoppingCart = new ShoppingCart
            {
                UserId = userId.Value,
            };
            
            await _shoppingCartRepository.InsertItemInShoppingCart(shoppingCart);

            var shoppingCartDto = new GetShoppingCartDto
            {
                Id = shoppingCart.Id,
                UserId = shoppingCart.UserId
            };

            return ServiceResult<GetShoppingCartDto>
                .Created(shoppingCartDto);
        }
        #endregion

        #region [- Delete() -]
        public async Task<ServiceResult<GetShoppingCartDto>> Delete( DeleteShoppingCartDto deleteShoppingCartDto)
        {
            if (deleteShoppingCartDto is null || deleteShoppingCartDto.Id <= 0)
            {
                return ServiceResult<GetShoppingCartDto>
                    .BadRequest("The shopping cart ID is invalid.");
            }

            var shoppingCart = await _shoppingCartRepository.SelectShoppingCartById(deleteShoppingCartDto.Id);
            if (shoppingCart is null)
            {
                return ServiceResult<GetShoppingCartDto>
                    .NotFound("Shopping cart was not found.");
            }
            var order = await _orderRepository.SelectOrderById(deleteShoppingCartDto.Id);
            if (order is null)
            {
                return ServiceResult<GetShoppingCartDto>
                    .NotFound("Order item was not found.");
            }

            if (!_currentUserService.CanAccess(order.UserId))
            {
                return ServiceResult<GetShoppingCartDto>.Forbidden(
                    "You are not allowed to access this order.");
            }

            var shoppingCartDto = new GetShoppingCartDto
            {
                Id = shoppingCart.Id,
                OrderId = shoppingCart.OrderId
            };

            await _shoppingCartRepository.DeleteItemInShoppingCart(shoppingCart);

            return ServiceResult<GetShoppingCartDto>
                .Success(shoppingCartDto);
        }
        #endregion

        #region [- GetShoppingCartById() -]
        public async Task<ServiceResult<GetShoppingCartDto?>> GetShoppingCartById(int id)
        {
            if (id <= 0)
            {
                return ServiceResult<GetShoppingCartDto?>
                    .BadRequest("The shopping cart ID is invalid.");
            }

            var shoppingCart = await _shoppingCartRepository.SelectShoppingCartById(id);
            if (shoppingCart is null)
            {
                return ServiceResult<GetShoppingCartDto?>
                    .NotFound("Shopping cart was not found.");
            }
            var order=await _orderRepository.SelectOrderById(id);
            if (order is null)
            {
                return ServiceResult<GetShoppingCartDto?>
                    .NotFound("Shopping cart was not found.");
            }
            //authorize
            if (_currentUserService.UserId!=order?.UserId)
            {
                return ServiceResult<GetShoppingCartDto?>.Forbidden("You are not allowed to access this shopping cart.");
            }

            var shoppingCartDto = new GetShoppingCartDto
            {
                Id = shoppingCart.Id,
                UserId= shoppingCart.UserId
            };

            return ServiceResult<GetShoppingCartDto?>
                .Success(shoppingCartDto);
        }
        #endregion

        
    }
}
