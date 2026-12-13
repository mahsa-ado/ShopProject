using ShopProject.ApplicationServices.Common;
using ShopProject.ApplicationServices.Contracts;
using ShopProject.ApplicationServices.Dtos.CartItems;
using ShopProject.Domain.DomainModels.ShoppingCarts;
using ShopProject.Domain.Services.Contracts;

namespace ShopProject.ApplicationServices.Services
{
    public class CartItemService : ICartItemService
    {
        private readonly ICartItemRepository _cartItemRepository;

        #region [- Ctor -]
        public CartItemService(ICartItemRepository cartItemRepository)
        {
            _cartItemRepository = cartItemRepository;
        }
        #endregion

        #region [- PostCartItem() -]
        public async Task<ServiceResult<GetCartItemDto>> PostCartItem(PostCartItemDto postCartItemDto)
        {
            if (postCartItemDto is null)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("Cart item data was not provided.");
            }

            if (postCartItemDto.CartId <= 0 || postCartItemDto.ProductId <= 0 || postCartItemDto.Quantity <= 0)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("Cart item data is invalid.");
            }

            var cartItem = new CartItem
            {
                CartId = postCartItemDto.CartId,
                ProductId = postCartItemDto.ProductId,
                Quantity = postCartItemDto.Quantity,
                ShoppingCart = null!,
                Product = null!
            };

            await _cartItemRepository.InsertCartItem(cartItem);

            var cartItemDto = new GetCartItemDto
            {
                Id = cartItem.Id,
                CartId = cartItem.CartId,
                ProductId = cartItem.ProductId,
                Quantity = cartItem.Quantity
            };

            return ServiceResult<GetCartItemDto>.Created(cartItemDto);
        }
        #endregion

        #region [- PutCartItem() -]
        public async Task<ServiceResult<GetCartItemDto>> PutCartItem(PutCartItemDto putCartItemDto)
        {
            if (putCartItemDto is null)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("Cart item data was not provided.");
            }

            if (putCartItemDto.Id <= 0 || putCartItemDto.Quantity <= 0)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("Cart item data is invalid.");
            }

            var existingCartItem = await _cartItemRepository
                .SelectCartItemById(putCartItemDto.Id);

            if (existingCartItem is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Cart item was not found.");
            }

            existingCartItem.Quantity = putCartItemDto.Quantity;

            await _cartItemRepository.UpdateCartItem(existingCartItem);

            var cartItemDto = new GetCartItemDto
            {
                Id = existingCartItem.Id,
                CartId = existingCartItem.CartId,
                ProductId = existingCartItem.ProductId,
                Quantity = existingCartItem.Quantity
            };

            return ServiceResult<GetCartItemDto>.Success(cartItemDto);
        }
        #endregion

        #region [- Delete() -]
        public async Task<ServiceResult<GetCartItemDto>> Delete(DeleteCartItemDto deleteCartItemDto)
        {
            if (deleteCartItemDto is null || deleteCartItemDto.Id <= 0)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("The cart item ID is invalid.");
            }

            var cartItem = await _cartItemRepository
                .SelectCartItemById(deleteCartItemDto.Id);

            if (cartItem is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Cart item was not found.");
            }

            var cartItemDto = new GetCartItemDto
            {
                Id = cartItem.Id,
                CartId = cartItem.CartId,
                ProductId = cartItem.ProductId,
                Quantity = cartItem.Quantity
            };

            await _cartItemRepository.DeleteCartItem(cartItem);

            return ServiceResult<GetCartItemDto>.Success(cartItemDto);
        }
        #endregion

        #region [- IncreaseQuantity() -]
        public async Task<ServiceResult<GetCartItemDto>> IncreaseQuantity(int cartItemId, int amount)
        {
            if (cartItemId <= 0 || amount <= 0)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("Cart item ID and amount must be greater than zero.");
            }

            var cartItem = await _cartItemRepository.SelectCartItemById(cartItemId);
            if (cartItem is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Cart item was not found.");
            }

            cartItem.Quantity += amount;
            await _cartItemRepository.UpdateCartItem(cartItem);

            var cartItemDto = new GetCartItemDto
            {
                Id = cartItem.Id,
                CartId = cartItem.CartId,
                ProductId = cartItem.ProductId,
                Quantity = cartItem.Quantity
            };

            return ServiceResult<GetCartItemDto>.Success(cartItemDto);

        }
        #endregion

        #region [- DecreaseQuantity() -]
        public async Task<ServiceResult<GetCartItemDto>> DecreaseQuantity(int cartItemId, int amount)
        {
            if (cartItemId <= 0 || amount <= 0)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("Cart item ID and amount must be greater than zero.");
            }

            var cartItem = await _cartItemRepository.SelectCartItemById(cartItemId);
            if (cartItem is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Cart item was not found.");
            }

            if (amount >= cartItem.Quantity)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("Cart item quantity cannot be less than one.");
            }

            cartItem.Quantity -= amount;
            await _cartItemRepository.UpdateCartItem(cartItem);

            var cartItemDto = new GetCartItemDto
            {
                Id = cartItem.Id,
                CartId = cartItem.CartId,
                ProductId = cartItem.ProductId,
                Quantity = cartItem.Quantity
            };

            return ServiceResult<GetCartItemDto>.Success(cartItemDto);
        }
        #endregion

        #region [- SetQuantity() -]
        public async Task<ServiceResult<GetCartItemDto>> SetQuantity(int cartItemId, int quantity)
        {
            if (cartItemId <= 0 || quantity <= 0)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("Cart item ID and quantity must be greater than zero.");
            }

            var cartItem = await _cartItemRepository.SelectCartItemById(cartItemId);
            if (cartItem is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Cart item was not found.");
            }

            cartItem.Quantity = quantity;
            await _cartItemRepository.UpdateCartItem(cartItem);

            var cartItemDto = new GetCartItemDto
            {
                Id = cartItem.Id,
                CartId = cartItem.CartId,
                ProductId = cartItem.ProductId,
                Quantity = cartItem.Quantity
            };

            return ServiceResult<GetCartItemDto>.Success(cartItemDto);
        }
        #endregion
    }
}
