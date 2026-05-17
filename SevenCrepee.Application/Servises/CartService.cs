using FluentValidation;
using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCrepee.Application.Abstraction;
using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<AddToCartRequest> _addToCartValidator;
        private readonly IValidator<UpdateCartItemRequest> _updateCartItemValidator;

        public CartService(IUnitOfWork unitOfWork, IValidator<AddToCartRequest> addToCartValidator, IValidator<UpdateCartItemRequest> updateCartItemValidator)
        {
            _unitOfWork = unitOfWork;
            _addToCartValidator = addToCartValidator;
            _updateCartItemValidator = updateCartItemValidator;
        }

        public async Task<GeneralResult<CartDto>> AddToCartAsync(string userId, AddToCartRequest request)
        {
            var validationResult = await _addToCartValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
                return GeneralResult<CartDto>.ValidationFailure(errors);
            }

            var product = await _unitOfWork.Products.GetByIdAsync(request.ProductId);
            if (product == null || !product.IsActive)
                return GeneralResult<CartDto>.Failure("Product not found or inactive.");

            ProductVariant? variant = null;
            if (request.VariantId.HasValue)
            {
                variant = await _unitOfWork.ProductVariants.GetByIdAsync(request.VariantId.Value);
                if (variant == null || !variant.IsActive || variant.ProductId != request.ProductId)
                    return GeneralResult<CartDto>.Failure("Product variant not found, inactive, or does not belong to the specified product.");
            }

            var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    Status = "Active",
                    CartItems = new List<CartItem>()
                };
                _unitOfWork.Carts.Add(cart);
                await _unitOfWork.SaveChangesAsync();
            }

            var requestedExtraIds = request.ExtraIds ?? new List<int>();

            var existingCartItem = cart.CartItems.FirstOrDefault(ci =>
                ci.ProductId == request.ProductId &&
                ci.VariantId == request.VariantId &&
                ci.Extras.Select(e => e.ExtraId).OrderBy(id => id).SequenceEqual(requestedExtraIds.OrderBy(id => id))
            );

            if (existingCartItem != null)
            {
                existingCartItem.Quantity += request.Quantity;
            }
            else
            {
                var cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = request.ProductId,
                    VariantId = request.VariantId,
                    Quantity = request.Quantity,
                    UnitPrice = variant?.Price ?? product.BasePrice,
                    Note = request.Notes,
                    Extras = new List<CartItemExtra>()
                };
                _unitOfWork.CartItems.Add(cartItem);

                if (requestedExtraIds.Any())
                {
                    var extras = await _unitOfWork.Extras.GetAllAsync(
                        filter: e => requestedExtraIds.Contains(e.Id) && e.IsActive
                    );

                    foreach (var extra in extras)
                    {
                        cartItem.Extras.Add(new CartItemExtra
                        {
                            ExtraId = extra.Id,
                            Quantity = 1,
                            UnitPrice = extra.Price
                        });
                    }
                }
            }

            await _unitOfWork.SaveChangesAsync();

            cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            if (cart == null)
                return GeneralResult<CartDto>.Failure("Cart not found.");

            return GeneralResult<CartDto>.Success(MapToCartDto(cart), "Item added to cart successfully.");
        }

        public async Task<GeneralResult> ClearCartAsync(string userId)
        {
            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            if (cart == null)
                return GeneralResult.Failure("Cart not found.");

            _unitOfWork.CartItems.DeleteRange(cart.CartItems);
            await _unitOfWork.SaveChangesAsync();
            return GeneralResult.Success("Cart cleared successfully.");
        }

        public async Task<GeneralResult<CartDto>> GetCartAsync(string userId)
        {
            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            if (cart == null)
                return GeneralResult<CartDto>.Failure("Cart not found.");

            return GeneralResult<CartDto>.Success(MapToCartDto(cart));
        }

        public async Task<GeneralResult> RemoveFromCartAsync(string userId, int productId)
        {
            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            if (cart == null)
                return GeneralResult.Failure("Cart not found.");

            var cartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);
            if (cartItem == null)
                return GeneralResult.Failure("Product not found in cart.");

            _unitOfWork.CartItems.Delete(cartItem);
            await _unitOfWork.SaveChangesAsync();
            return GeneralResult.Success("Item removed from cart successfully.");
        }

        public async Task<GeneralResult<CartDto>> UpdateCartItemAsync(string userId, int cartItemId, UpdateCartItemRequest request)
        {
            var validationResult = _updateCartItemValidator.Validate(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
                return GeneralResult<CartDto>.ValidationFailure(errors);
            }

            var cartItem = await _unitOfWork.CartItems.GetAsync(
                ci => ci.Id == cartItemId && ci.Cart.UserId == userId,
                trackChanges: true,
                ci => ci.Cart);
            if (cartItem == null)
                return GeneralResult<CartDto>.Failure("Cart item not found.");

            cartItem.Quantity = request.Quantity;
            await _unitOfWork.SaveChangesAsync();

            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            if (cart == null)
                return GeneralResult<CartDto>.Failure("Cart not found.");

            return GeneralResult<CartDto>.Success(MapToCartDto(cart), "Cart item updated successfully.");
        }

        private static CartDto MapToCartDto(Cart cart)
        {
            var cartItems = cart.CartItems.Select(ci =>
            {
                var itemExtras = ci.Extras.Select(e => new CartItemExtraDto(
                    e.Id,
                    e.Extra.NameEn,
                    e.UnitPrice * e.Quantity));

                return new CartItemDto(
                    ci.Id,
                    ci.CartId,
                    ci.ProductId,
                    ci.VariantId,
                    ci.Quantity,
                    ci.UnitPrice,
                    ci.Note,
                    itemExtras);
            }).ToList();

            // extras price per unit summed, then multiplied by item quantity
            var subtotal = cartItems.Sum(ci => (ci.UnitPrice + ci.Extras.Sum(e => e.Price)) * ci.Quantity);
            var shippingCost = 0m;
            var totalAmount = subtotal + shippingCost;

            return new CartDto(
                cart.Id,
                cart.UserId,
                cart.Status,
                cart.CouponCode,
                cartItems,
                subtotal,
                shippingCost,
                totalAmount);
        }
    }
}