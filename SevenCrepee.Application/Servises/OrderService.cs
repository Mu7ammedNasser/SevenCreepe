using Microsoft.Extensions.Logging;
using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCrepee.Application.Abstraction;
using SevenCrepee.Application.DTOs;
using SevenCreppe.Infrastructure.Services;

namespace SevenCrepee.Application.Servises
{

    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOrderPricingService _pricingService;
        private readonly IOrderMappingService _mappingService;
        private readonly IKashierPaymentService _paymentService;
        private readonly ILogger<OrderService> _logger;
        public OrderService(
            IUnitOfWork unitOfWork,
            IOrderPricingService pricingService,
            IOrderMappingService mappingService,
            IKashierPaymentService paymentService,
            ILogger<OrderService> logger)
        {
            _unitOfWork = unitOfWork;
            _pricingService = pricingService;
            _mappingService = mappingService;
            _paymentService = paymentService;
            _logger = logger;
        }


        public async Task<GeneralResult<string>> PlaceOrderAsync(string userId,PlaceOrderDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);

                if (cart is null || cart.CartItems.Count == 0)
                    return GeneralResult<string>.Failure("Your cart is empty. Please add items to your cart before placing an order.");

                var area = await _unitOfWork.Areas.GetByIdAsync(dto.AreaId);
                if (area == null || !area.IsActive)
                    return await FailAndRollbackAsync("Selected delivery area is invalid or inactive.");


                var (subtotal, totalAmount) =
                    _pricingService.CalculateOrderTotals(cart.CartItems, area.ShippingPrice);

                var order = BuildOrder(userId, dto, subtotal, area.ShippingPrice, totalAmount);

                _unitOfWork.Orders.Add(order);
                await _unitOfWork.SaveChangesAsync();

                var orderItems = _mappingService.MapCartItemsToOrderItems(
                    cart.CartItems, order.Id, userId);

                _unitOfWork.OrderItems.AddRange(orderItems);
                await _unitOfWork.SaveChangesAsync();


                var orderItemExtras = _mappingService.MapCartItemExtrasToOrderItemExtras(
                    cart.CartItems, orderItems);

                if (orderItemExtras.Count > 0)
                {
                    _unitOfWork.OrderItemExtras.AddRange(orderItemExtras);
                }
                await _unitOfWork.SaveChangesAsync();

                var paymentResult = await _paymentService.ChargeAsync(dto.UserId, totalAmount, order.Id.ToString());
                if (!paymentResult.IsSuccess)
                    return await FailAndRollbackAsync(paymentResult.Message);

                _unitOfWork.CartItems.DeleteRange(cart.CartItems);

                await _unitOfWork.SaveChangesAsync();


                await _unitOfWork.CommitTransactionAsync();

                return GeneralResult<string>.Success(paymentResult.PaymentUrl, "Order placed successfully. Please redirect to payment.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to place order for user {UserId}.", userId);
                await _unitOfWork.RollbackTransactionAsync();
                return GeneralResult<string>.Failure("An unexpected error occurred while placing the order.");
            }
        }

        #region  Private Helpers 


        private async Task<GeneralResult<string>> FailAndRollbackAsync(string message)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return GeneralResult<string>.Failure(message);
        }

        private static Order BuildOrder(
            string userId,
            PlaceOrderDto dto,
            decimal subtotal,
            decimal shippingPrice,
            decimal totalAmount)
        {
            return new Order
            {
                UserId = userId,
                Status = OrderStatus.Pending,
                Subtotal = subtotal, // Price of items only
                ShippingPrice = shippingPrice, // Area-based shipping fee
                TotalAmount = totalAmount, // subtotal + shipping
                PaymentMethod = dto.PaymentMethod,
                PaymentStatus = PaymentStatus.Pending,
                AreaId = dto.AreaId,
                CustomerName = dto.CustomerName,
                PhoneNumber = dto.PhoneNumber,
                ShippingAddress = dto.ShippingAddress
            };
        }

        #endregion
    }
}
