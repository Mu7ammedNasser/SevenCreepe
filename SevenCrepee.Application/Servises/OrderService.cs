using System;
using System.Threading.Tasks;
using SevenCreepe.Domain;
using SevenCreepe.Domain.Repositories;
using SevenCrepee.Application.Abstraction;
using SevenCrepee.Application.DTOs;

namespace SevenCrepee.Application.Servises
{

    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOrderPricingService _pricingService;
        private readonly IOrderMappingService _mappingService;

        public OrderService(
            IUnitOfWork unitOfWork,
            IOrderPricingService pricingService,
            IOrderMappingService mappingService)
        {
            _unitOfWork = unitOfWork;
            _pricingService = pricingService;
            _mappingService = mappingService;
        }

    
        public async Task<GeneralResult<int>> PlaceOrderAsync(PlaceOrderDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                // 1-Validate Cart 
                var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(dto.UserId);

                if (cart is null || cart.CartItems.Count == 0)
                    return await FailAndRollbackAsync("Cart is empty or not found.");

                // 1.5-Validate Area
                var area = await _unitOfWork.Areas.GetByIdAsync(dto.AreaId);
                if (area == null || !area.IsActive)
                    return await FailAndRollbackAsync("Selected delivery area is invalid or inactive.");

                // 2-Calculate Pricing
                var (subtotal, totalAmount) =
                    _pricingService.CalculateOrderTotals(cart.CartItems, area.ShippingPrice);

                // 3-Create Order
                var order = BuildOrder(dto, subtotal, area.ShippingPrice, totalAmount);

                _unitOfWork.Orders.Add(order);
                await _unitOfWork.SaveChangesAsync(); // Generates order.Id

                // 4-Map CartItems  TO OrderItems 
                var orderItems = _mappingService.MapCartItemsToOrderItems(
                    cart.CartItems, order.Id, dto.UserId);

                _unitOfWork.OrderItems.AddRange(orderItems);
                await _unitOfWork.SaveChangesAsync(); // Generates orderItem.Id(s)

                // 5-Map CartItemExtras TO OrderItemExtras 
                var orderItemExtras = _mappingService.MapCartItemExtrasToOrderItemExtras(
                    cart.CartItems, orderItems);

                if (orderItemExtras.Count > 0)
                {
                    _unitOfWork.OrderItemExtras.AddRange(orderItemExtras);
                }

                // 6-Implement Payment Service (TODO)
                // var paymentResult = await _paymentService.ChargeAsync(userId, totalAmount, paymentMethod);
                // if (!paymentResult.IsSuccess) return await FailAndRollbackAsync(paymentResult.Message);

                // 7-Clear Cart
                //_unitOfWork.Carts.Delete(cart);

                await _unitOfWork.CommitTransactionAsync();

                return GeneralResult<int>.Success(order.Id, "Order placed successfully.");
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return GeneralResult<int>.Failure("An unexpected error occurred while placing the order.");
            }
        }

        #region  Private Helpers 


        private async Task<GeneralResult<int>> FailAndRollbackAsync(string message)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return GeneralResult<int>.Failure(message);
        }

        private static Order BuildOrder(
            PlaceOrderDto dto,
            decimal subtotal,
            decimal shippingPrice,
            decimal totalAmount)
        {
            return new Order
            {
                UserId = dto.UserId,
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
