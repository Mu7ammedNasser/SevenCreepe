using FluentValidation;
using FluentValidation;
using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCrepee.Application.Abstraction;
using SevenCrepee.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            try
            {
                //validate request
                var validationResult = await _addToCartValidator.ValidateAsync(request);
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
                    return GeneralResult<CartDto>.ValidationFailure(errors);
                }

                //check if product exists
                var product = await _unitOfWork.Products.GetByIdAsync(request.ProductId);
                if (product == null || !product.IsActive)
                {
                    return GeneralResult<CartDto>.Failure("Product not found or inactive.");
                }

                // check if variant exists if variant id provided
                ProductVariant? variant = null;
                if (request.VariantId.HasValue)
                {
                    variant = await _unitOfWork.ProductVariants.GetByIdAsync(request.VariantId.Value);
                    if (variant == null || !variant.IsActive || variant.ProductId != request.ProductId)
                    {
                        return GeneralResult<CartDto>.Failure("Product variant not found, inactive, or does not belong to the specified product.");
                    }
                }
                //verfiy cart exists for user, if not create new cart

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

                //check if cart item already exists for the same product and variant, if so update quantity
                var existingCartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == request.ProductId && ci.VariantId == request.VariantId);
                CartItem cartItem;
                if (existingCartItem != null)
                {
                    existingCartItem.Quantity += request.Quantity;
                    cartItem = existingCartItem;
                }
                else
                {
                    cartItem = new CartItem
                    {
                        CartId = cart.Id,
                        ProductId = request.ProductId,
                        VariantId = request.VariantId,
                        Quantity = request.Quantity,
                        UnitPrice = variant?.Price ?? product.BasePrice,
                        Note = request.Notes
                    };
                    _unitOfWork.CartItems.Add(cartItem);
                }

                if (request.ExtraIds != null && request.ExtraIds.Any())
                {
                    var extras = await _unitOfWork.Extras.GetAllAsync(
                        filter: e => request.ExtraIds.Contains(e.Id) && e.IsActive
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

                await _unitOfWork.SaveChangesAsync();


                cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
                if (cart == null)
                {
                    return GeneralResult<CartDto>.Failure("Cart not found.");
                }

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

                var subtotal = cartItems.Sum(ci => (ci.UnitPrice * ci.Quantity) + ci.Extras.Sum(e => e.Price));
                var shippingCost = 0m;
                var totalAmount = subtotal + shippingCost;

                var cartDto = new CartDto(
                    cart.Id,
                    cart.UserId,
                    cart.Status,
                    cart.CouponCode,
                    cartItems,
                    subtotal,
                    shippingCost,
                    totalAmount);

                return GeneralResult<CartDto>.Success(cartDto, "Item added to cart successfully.");
            }
            catch (Exception ex)
            {
                // log exception here
                return GeneralResult<CartDto>.Failure("An error occurred while adding item to cart.");
            }

        }
        
        public async Task<GeneralResult> ClearCartAsync(string userId)
        {
            var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
            if (cart == null)
            {
                return GeneralResult.Failure("Cart not found.");
            }

            _unitOfWork.CartItems.DeleteRange(cart.CartItems);
            await _unitOfWork.SaveChangesAsync();
            return GeneralResult.Success("Cart cleared successfully.");
        }

        public async Task<GeneralResult<CartDto>> GetCartAsync(string userId)
        {
            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            if (cart == null)
            {
                return GeneralResult<CartDto>.Failure("Cart not found.");
            }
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

            var subtotal = cartItems.Sum(ci => (ci.UnitPrice * ci.Quantity) + ci.Extras.Sum(e => e.Price));
            var shippingCost = 0m;
            var totalAmount = subtotal + shippingCost;
            var cartDto = new CartDto(
                cart.Id,
                cart.UserId,
                cart.Status,
                cart.CouponCode,
                cartItems,
                subtotal,
                shippingCost,
                totalAmount);
            return GeneralResult<CartDto>.Success(cartDto);



        }

        public async Task<GeneralResult> RemoveFromCartAsync(string userId, int productId)
        {
            var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
            if (cart == null)
            {
                return GeneralResult.Failure("Cart not found.");
            }

            var cartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);
            if (cartItem == null)
            {
                return GeneralResult.Failure("Product not found in cart.");
            }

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

            var cartItem = await _unitOfWork.CartItems.GetByIdAsync(cartItemId);
            if (cartItem == null || cartItem.Cart.UserId != userId)
            {
                return GeneralResult<CartDto>.Failure("Cart item not found.");
            }

            cartItem.Quantity = request.Quantity;
            await _unitOfWork.SaveChangesAsync();

            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            if (cart == null)
            {
                return GeneralResult<CartDto>.Failure("Cart not found.");
            }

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

            var subtotal = cartItems.Sum(ci => (ci.UnitPrice * ci.Quantity) + ci.Extras.Sum(e => e.Price));
            var shippingCost = 0m;
            var totalAmount = subtotal + shippingCost;

            var cartDto = new CartDto(
                cart.Id,
                cart.UserId,
                cart.Status,
                cart.CouponCode,
                cartItems,
                subtotal,
                shippingCost,
                totalAmount);

            return GeneralResult<CartDto>.Success(cartDto, "Cart item updated successfully.");
        }
    }
}
