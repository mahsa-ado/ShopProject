using ShopProject.Application.Common;
using ShopProject.Application.Contracts;
using ShopProject.Application.Dtos.CartItemDtos;
using ShopProject.Application.Security;
using ShopProject.Domain.Entities.Products;
using ShopProject.Domain.Entities.ShoppingCarts;
using ShopProject.Domain.Repositories;

namespace ShopProject.Application.Services
{
    public class CartItemService : ICartItemService
    {
        private readonly ICartItemRepository _cartItemRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IProductRepository _productRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly  IShoppingCartRepository _shoppingCartRepository;


        #region [- Ctor -]
        public CartItemService(
            ICartItemRepository cartItemRepository,
            IProductRepository productRepository,
            ICurrentUserService currentUserService,
            IShoppingCartRepository shoppingCartRepository,
            IOrderRepository orderRepository
            )
        {
            _cartItemRepository = cartItemRepository;
            _productRepository = productRepository;
            _currentUserService=currentUserService;
            _shoppingCartRepository = shoppingCartRepository;
            _orderRepository = orderRepository;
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
            var shoppingCart = await _shoppingCartRepository .SelectShoppingCartById(postCartItemDto.CartId);

            if (shoppingCart is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Shopping cart was not found.");
            }

            // authorize
            if (    _currentUserService.UserId != shoppingCart.Order.UserId)
            {
                return ServiceResult<GetCartItemDto>
                    .Forbidden("Only the cart owner can access this cart.");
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
        public async Task<ServiceResult<GetCartItemDto>> PutCartItem(int id, PutCartItemDto putCartItemDto)
        {
            if (putCartItemDto is null)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("Cart item data was not provided.");
            }

            if (id <= 0 || putCartItemDto.Quantity <= 0)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("Cart item data is invalid.");
            }

            var existingCartItem = await _cartItemRepository
                .SelectCartItemById(id);

            if (existingCartItem is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Cart item was not found.");
            }

            var shoppingCart = await _shoppingCartRepository.SelectShoppingCartById(existingCartItem.CartId);

            if (shoppingCart is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Shopping cart was not found.");
            }
            //authorize
            if (_currentUserService.UserId != shoppingCart.Order.UserId)
            {
                return ServiceResult<GetCartItemDto>
                    .Forbidden("Only the cart owner can access this cart.");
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

        #region [- DeleteCartItem() -]
        public async Task<ServiceResult<GetCartItemDto>> DeleteCartItem(DeleteCartItemDto deleteCartItemDto)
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

            var shoppingCart = await _shoppingCartRepository.SelectShoppingCartById(cartItem.CartId);

            if (shoppingCart is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Shopping cart was not found.");
            }
            //authorize
            if (_currentUserService.UserId != shoppingCart.Order.UserId)
            {
                return ServiceResult<GetCartItemDto>
                    .Forbidden("Only the cart owner can access this cart.");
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
            //
            var shoppingCart = await _shoppingCartRepository.SelectShoppingCartById(cartItem.CartId);

            if (shoppingCart is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Shopping cart was not found.");
            }

            // authorize
            if (_currentUserService.UserId != shoppingCart.Order.UserId)
            {
                return ServiceResult<GetCartItemDto>
                    .Forbidden("Only the cart owner can access this cart.");
            }

            var product = await _productRepository.SelectProductById(cartItem.ProductId);
            if (product is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Product was not found.");
            }

            if (product.Stock <= 0)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("The product is out of stock.");
            }

            if (cartItem.Quantity + amount > product.Stock)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("Requested quantity exceeds available stock.");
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

            var shoppingCart = await _shoppingCartRepository.SelectShoppingCartById(cartItem.CartId);

            if (shoppingCart is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Shopping cart was not found.");
            }

            // authorize
            if (_currentUserService.UserId != shoppingCart.Order.UserId)
            {
                return ServiceResult<GetCartItemDto>
                    .Forbidden("Only the cart owner can access this cart.");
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
            var shoppingCart= await _shoppingCartRepository.SelectShoppingCartById(cartItem.CartId);


            if (shoppingCart is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Shopping cart was not found.");
            }

           var order = await _orderRepository
                .SelectOrderById(shoppingCart.OrderId);

            if (order is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Order was not found.");
            }
            // authorize
            if (_currentUserService.UserId != order.UserId)
            {
                return ServiceResult<GetCartItemDto>
                    .Forbidden("Only the cart owner can access this cart.");
            }

            cartItem.Quantity = quantity;
            if (cartItem.Quantity<=0)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("quantity in not valid");
            }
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
