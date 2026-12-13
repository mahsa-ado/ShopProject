using ShopProject.ApplicationServices.Common;
using ShopProject.ApplicationServices.Contracts;
using ShopProject.ApplicationServices.Dtos.ShoppingCartDtos;
using ShopProject.Domain.DomainModels.ShoppingCarts;
using ShopProject.Domain.Services.Contracts;

namespace ShopProject.ApplicationServices.Services
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly IShoppingCartRepository _shoppingCartRepository;

        #region [- Ctor -]
        public ShoppingCartService(IShoppingCartRepository shoppingCartRepository)
        {
            _shoppingCartRepository = shoppingCartRepository;
        }
        #endregion

        #region [- Put() -]
        public async Task<ServiceResult<GetShoppingCartDto>> Put(PutShoppingCartDto putShoppingCartDto)
        {
            if (putShoppingCartDto is null)
            {
                return ServiceResult<GetShoppingCartDto>
                    .BadRequest("Shopping cart data was not provided.");
            }

            if (putShoppingCartDto.Id <= 0 || putShoppingCartDto.OrderId <= 0)
            {
                return ServiceResult<GetShoppingCartDto>
                    .BadRequest("Shopping cart data is invalid.");
            }

            var shoppingCart = await _shoppingCartRepository.SelectShoppingCartById(putShoppingCartDto.Id);
            shoppingCart.OrderId = putShoppingCartDto.OrderId;
            await _shoppingCartRepository.UpdateShoppingCart(shoppingCart);

            if (shoppingCart is null)
            {
                return ServiceResult<GetShoppingCartDto>
                    .NotFound("Shopping cart was not found.");
            }


            var shoppingCartDto = new GetShoppingCartDto
            {
                Id = shoppingCart.Id,
                OrderId = shoppingCart.OrderId
            };

            return ServiceResult<GetShoppingCartDto>
                .Success(shoppingCartDto);
        }
        #endregion

        #region [- Post() -]
        public async Task<ServiceResult<GetShoppingCartDto>> Post(
            PostShoppingCartDto postShoppingCartDto)
        {
            if (postShoppingCartDto is null)
            {
                return ServiceResult<GetShoppingCartDto>
                    .BadRequest("Shopping cart data was not provided.");
            }

            if (postShoppingCartDto.OrderId <= 0)
            {
                return ServiceResult<GetShoppingCartDto>
                    .BadRequest("Order ID is invalid.");
            }

            var shoppingCart = new ShoppingCart
            {
                OrderId = postShoppingCartDto.OrderId,
                Order = null!
            };

            await _shoppingCartRepository.InsertItemInShoppingCart(shoppingCart);

            var shoppingCartDto = new GetShoppingCartDto
            {
                Id = shoppingCart.Id,
                OrderId = shoppingCart.OrderId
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

            var shoppingCartDto = new GetShoppingCartDto
            {
                Id = shoppingCart.Id,
                OrderId = shoppingCart.OrderId
            };

            return ServiceResult<GetShoppingCartDto?>
                .Success(shoppingCartDto);
        }
        #endregion

        #region [- GetShoppingCartByOrderId() -]
        public async Task<ServiceResult<GetShoppingCartDto?>> GetShoppingCartByOrderId(int orderId)
        {
            if (orderId <= 0)
            {
                return ServiceResult<GetShoppingCartDto?>
                    .BadRequest("The order ID is invalid.");
            }

            var shoppingCart = await _shoppingCartRepository.SelectShoppingCartByOrderId(orderId);

            if (shoppingCart is null)
            {
                return ServiceResult<GetShoppingCartDto?>
                    .NotFound("Shopping cart was not found.");
            }

            var shoppingCartDto = new GetShoppingCartDto
            {
                Id = shoppingCart.Id,
                OrderId = shoppingCart.OrderId
            };

            return ServiceResult<GetShoppingCartDto?>
                .Success(shoppingCartDto);
        }
        #endregion
    }
}
