using ShopProject.Application.Common;
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.ShoppingCartDtos;
using ShopProject.Application.Security;
using ShopProject.Domain.Entities.ShoppingCarts;
using ShopProject.Domain.Repositories;

namespace ShopProject.Application.Services
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly IShoppingCartRepository _shoppingCartRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ITransactionalExecutor _transactionalExecutor;
        #region [- Ctor -]
        public ShoppingCartService(
            IShoppingCartRepository shoppingCartRepository,
            ICurrentUserService currentUserService,
            ITransactionalExecutor transactionalExecutor)
        {
            _shoppingCartRepository = shoppingCartRepository;
            _currentUserService = currentUserService;
            _transactionalExecutor = transactionalExecutor;
        }
        #endregion

        #region [- PostShoppingCart() -]
        public async Task<ServiceResult<GetShoppingCartDto>> PostShoppingCart()
        {
            var userId = _currentUserService.UserId;
            if (userId is null || userId <= 0)
            {
                return ServiceResult<GetShoppingCartDto>
                    .Unauthorized("You must be logged in to access a shopping cart.");
            }

            return await _transactionalExecutor.ExecuteSerializableAsync(
                async () =>
                {
                    var cart = await _shoppingCartRepository
                        .SelectShoppingCartByUserId(userId.Value);

                    if (cart is not null)
                    {
                        return ServiceResult<GetShoppingCartDto>.Success(ToDto(cart));
                    }

                    cart = new ShoppingCart { UserId = userId.Value };
                    await _shoppingCartRepository.Insert(cart);

                    return ServiceResult<GetShoppingCartDto>.Created(ToDto(cart));
                },
                result => result.IsSuccess);
        }
        #endregion

        #region [- DeleteShoppingCart() -]
        public async Task<ServiceResult<GetShoppingCartDto>> DeleteShoppingCart( DeleteShoppingCartDto deleteShoppingCartDto)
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
            if (_currentUserService.UserId != shoppingCart.UserId)
            {
                return ServiceResult<GetShoppingCartDto>.Forbidden(
                    "Only the cart owner can access this shopping cart.");
            }

            await _shoppingCartRepository.Delete(shoppingCart);

            return ServiceResult<GetShoppingCartDto>.Success(ToDto(shoppingCart));
        }
        #endregion

        #region [- GetByIdShoppingCart() -]
        public async Task<ServiceResult<GetShoppingCartDto?>> GetByIdShoppingCart(int id)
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
            //authorize
            if (_currentUserService.UserId != shoppingCart.UserId)
            {
                return ServiceResult<GetShoppingCartDto?>.Forbidden("You are not allowed to access this shopping cart.");
            }

            return ServiceResult<GetShoppingCartDto?>.Success(ToDto(shoppingCart));
        }
        #endregion

        #region [- ToDto() -]
        private static GetShoppingCartDto ToDto(ShoppingCart shoppingCart)
        {
            var dto= new GetShoppingCartDto
            {
                Id = shoppingCart.Id,
                UserId = shoppingCart.UserId
            };
            return dto;
        } 
        #endregion
    }
}
