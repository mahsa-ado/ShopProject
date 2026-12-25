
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
        private readonly IShoppingCartRepository _shoppingCartRepository;

        #region [- Ctor -]

        public CartItemService(
            ICartItemRepository cartItemRepository,
            IProductRepository productRepository,
            ICurrentUserService currentUserService,
            IShoppingCartRepository shoppingCartRepository)
        {
            _cartItemRepository = cartItemRepository;
            _productRepository = productRepository;
            _currentUserService = currentUserService;
            _shoppingCartRepository = shoppingCartRepository;
        }

        #endregion

        #region [- PostCartItem() -]

        public async Task<ServiceResult<GetCartItemDto>> PostCartItem(
            PostCartItemDto postCartItemDto)
        {
            // Validate request.
            if (postCartItemDto is null)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("Cart item data was not provided.");
            }

            if (postCartItemDto.CartId <= 0 ||
                postCartItemDto.ProductId <= 0 ||
                postCartItemDto.Quantity <= 0)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("Cart item data is invalid.");
            }

            // Find shopping cart.
            var shoppingCart = await _shoppingCartRepository
                .SelectShoppingCartById(postCartItemDto.CartId);

            if (shoppingCart is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Shopping cart was not found.");
            }

            // Authorization.
            if (_currentUserService.UserId != shoppingCart.UserId)
            {
                return ServiceResult<GetCartItemDto>
                    .Forbidden("Only the cart owner can access this cart.");
            }

            // Find product.
            var product = await _productRepository
                .SelectProductById(postCartItemDto.ProductId);

            if (product is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Product was not found.");
            }

            // Get existing cart items.
            var cartItems = await _cartItemRepository
                .SelectCartItemsByCartId(postCartItemDto.CartId);

            // Check whether the product already exists.
            var existingCartItem = cartItems
                .FirstOrDefault(x => x.ProductId == postCartItemDto.ProductId);

            if (existingCartItem is not null)
            {
                // Calculate new quantity safely.
                long newQuantity =
                    (long)existingCartItem.Quantity +
                    postCartItemDto.Quantity;

                if (newQuantity > int.MaxValue)
                {
                    return ServiceResult<GetCartItemDto>
                        .BadRequest("The requested quantity is too large.");
                }

                // Check available stock.
                if (newQuantity > product.Stock)
                {
                    return ServiceResult<GetCartItemDto>
                        .BadRequest("Requested quantity exceeds available stock.");
                }

                // Increase existing quantity.
                existingCartItem.Quantity = (int)newQuantity;

                await _cartItemRepository
                    .UpdateCartItem(existingCartItem);

                return ServiceResult<GetCartItemDto>
                    .Success(ToDto(existingCartItem));
            }

            // Check stock for a new cart item.
            if (postCartItemDto.Quantity > product.Stock)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("Requested quantity exceeds available stock.");
            }

            // Create new cart item.
            var cartItem = new CartItem
            {
                CartId = postCartItemDto.CartId,
                ProductId = postCartItemDto.ProductId,
                Quantity = postCartItemDto.Quantity,
                ShoppingCart = null!,
                Product = null!
            };

            await _cartItemRepository.InsertCartItem(cartItem);

            return ServiceResult<GetCartItemDto>
                .Created(ToDto(cartItem));
        }

        #endregion

        #region [- PutCartItem() -]

        public async Task<ServiceResult<GetCartItemDto>> PutCartItem(
            int id,
            PutCartItemDto putCartItemDto)
        {
            // بررسی شناسه و اطلاعات ورودی
            if (putCartItemDto is null || id <= 0 || putCartItemDto.Quantity <= 0)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("Cart item data is invalid.");
            }

            // پیدا کردن ردیف کالا در سبد
            var cartItem = await _cartItemRepository
                .SelectCartItemById(id);

            if (cartItem is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Cart item was not found.");
            }

            // پیدا کردن سبدی که این کالا داخلش است
            var shoppingCart = await _shoppingCartRepository
                .SelectShoppingCartById(cartItem.CartId);

            if (shoppingCart is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Shopping cart was not found.");
            }

            // فقط مالک سبد اجازه تغییر تعداد را دارد
            if (_currentUserService.UserId != shoppingCart.UserId)
            {
                return ServiceResult<GetCartItemDto>
                    .Forbidden("Only the cart owner can access this cart.");
            }

            // پیدا کردن محصول برای بررسی موجودی
            var product = await _productRepository
                .SelectProductById(cartItem.ProductId);

            if (product is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Product was not found.");
            }

            // تعداد درخواستی نباید از موجودی بیشتر باشد
            if (putCartItemDto.Quantity > product.Stock)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("Requested quantity exceeds available stock.");
            }

            // تنظیم تعداد جدید
            cartItem.Quantity = putCartItemDto.Quantity;

            await _cartItemRepository.UpdateCartItem(cartItem);

            return ServiceResult<GetCartItemDto>
                .Success(ToDto(cartItem));
        }

        #endregion

        #region [- DeleteCartItem() -]

        public async Task<ServiceResult<GetCartItemDto>> DeleteCartItem(
            DeleteCartItemDto deleteCartItemDto)
        {
            if (deleteCartItemDto is null ||
                deleteCartItemDto.Id <= 0)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("The cart item ID is invalid.");
            }

            // Find cart item.
            var cartItem = await _cartItemRepository
                .SelectCartItemById(deleteCartItemDto.Id);

            if (cartItem is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Cart item was not found.");
            }

            // Find shopping cart.
            var shoppingCart = await _shoppingCartRepository
                .SelectShoppingCartById(cartItem.CartId);

            if (shoppingCart is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Shopping cart was not found.");
            }

            // Authorization.
            if (_currentUserService.UserId != shoppingCart.UserId)
            {
                return ServiceResult<GetCartItemDto>
                    .Forbidden("Only the cart owner can access this cart.");
            }

            var cartItemDto = ToDto(cartItem);

            await _cartItemRepository.DeleteCartItem(cartItem);

            return ServiceResult<GetCartItemDto>
                .Success(cartItemDto);
        }

        #endregion

        #region [- GetCartItemsById() -]

        public async Task<ServiceResult<GetCartItemDto>> GetCartItemsById(int id)
        {
            if (id <= 0)
            {
                return ServiceResult<GetCartItemDto>
                    .BadRequest("Cart item ID is invalid.");
            }

            var cartItem = await _cartItemRepository
                .SelectCartItemById(id);

            if (cartItem is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Cart item was not found.");
            }

            var shoppingCart = await _shoppingCartRepository
                .SelectShoppingCartById(cartItem.CartId);

            if (shoppingCart is null)
            {
                return ServiceResult<GetCartItemDto>
                    .NotFound("Shopping cart was not found.");
            }

            if (_currentUserService.UserId is null)
            {
                return ServiceResult<GetCartItemDto>
                    .Unauthorized("You must be logged in to access this cart item.");
            }

            if (_currentUserService.UserId != shoppingCart.UserId)
            {
                return ServiceResult<GetCartItemDto>
                    .Forbidden("Only the cart owner can access this cart item.");
            }

            return ServiceResult<GetCartItemDto>
                .Success(ToDto(cartItem));
        }

        #endregion

        #region [- GetCartItemsByCartId() -]

        public async Task<ServiceResult<List<GetCartItemDto>>> GetCartItemsByCartId(int cartId)
        {
            if (cartId <= 0)
            {
                return ServiceResult<List<GetCartItemDto>>
                    .BadRequest("Shopping cart ID is invalid.");
            }

            var shoppingCart = await _shoppingCartRepository
                .SelectShoppingCartById(cartId);

            if (shoppingCart is null)
            {
                return ServiceResult<List<GetCartItemDto>>
                    .NotFound("Shopping cart was not found.");
            }

            if (_currentUserService.UserId is null)
            {
                return ServiceResult<List<GetCartItemDto>>
                    .Unauthorized("You must be logged in to access this cart.");
            }

            if (_currentUserService.UserId != shoppingCart.UserId)
            {
                return ServiceResult<List<GetCartItemDto>>
                    .Forbidden("Only the cart owner can access this cart.");
            }

            var cartItems = await _cartItemRepository
                .SelectCartItemsByCartId(cartId);

            var cartItemDtos = cartItems
                .Select(ToDto)
                .ToList();

            return ServiceResult<List<GetCartItemDto>>
                .Success(cartItemDtos);
        }

        #endregion

        #region [- ToDto() -]

        private static GetCartItemDto ToDto(CartItem cartItem)
        {
            return new GetCartItemDto
            {
                Id = cartItem.Id,
                CartId = cartItem.CartId,
                ProductId = cartItem.ProductId,
                Quantity = cartItem.Quantity
            };
        }

        #endregion
    }
}
