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


        public async Task<GeneralResult<string>> PlaceOrderAsync(string userId, PlaceOrderDto dto)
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
                    _unitOfWork.OrderItemExtras.AddRange(orderItemExtras);

                await _unitOfWork.SaveChangesAsync();

                // Cash orders: bypass payment gateway — confirm immediately
                if (dto.PaymentMethod == PaymentMethod.cash)
                {
                    // Clear the cart
                    var cashCart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
                    if (cashCart?.CartItems?.Count > 0)
                        _unitOfWork.CartItems.DeleteRange(cashCart.CartItems);

                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitTransactionAsync();

                    return GeneralResult<string>.Success(
                        order.Id.ToString(),
                        "Order placed successfully. You will pay on delivery.");
                }

                // Online orders: create payment session
                var paymentResult = await _paymentService.ChargeAsync(userId, totalAmount, order.Id.ToString());
                if (!paymentResult.IsSuccess)
                    return await FailAndRollbackAsync(paymentResult.Message);

                await _unitOfWork.CommitTransactionAsync();

                return GeneralResult<string>.Success(
                    paymentResult.PaymentUrl,
                    "Order placed successfully. Please redirect to payment.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to place order for user {UserId}.", userId);
                await _unitOfWork.RollbackTransactionAsync();
                return GeneralResult<string>.Failure("An unexpected error occurred while placing the order.");
            }
        }

        public async Task<GeneralResult<IEnumerable<OrderResponseDto>>> GetAllOrdersAsync(OrderStatus? status = null)
        {
            // Business rule:
            //   • Cash orders  → visible immediately (CashOnDelivery status)
            //   • Online orders → visible ONLY after payment is confirmed (Paid)
            System.Linq.Expressions.Expression<System.Func<Order, bool>> filter = o =>
                (o.PaymentMethod == PaymentMethod.cash || o.PaymentStatus == PaymentStatus.Paid) &&
                (!status.HasValue || o.Status == status.Value);

            var orders = await _unitOfWork.Orders.GetAllAsync(filter);

            var orderDtos = orders
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new OrderResponseDto
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    Status = o.Status.ToString(),
                    Subtotal = o.Subtotal,
                    ShippingPrice = o.ShippingPrice,
                    TotalAmount = o.TotalAmount,
                    PaymentMethod = o.PaymentMethod.ToString(),
                    PaymentStatus = o.PaymentStatus.ToString(),
                    ShippingAddress = o.ShippingAddress,
                    CustomerName = o.CustomerName,
                    PhoneNumber = o.PhoneNumber,
                    AreaId = o.AreaId,
                    CreatedAt = o.CreatedAt
                });

            return GeneralResult<IEnumerable<OrderResponseDto>>.Success(orderDtos, "Orders retrieved successfully");
        }

        public async Task<GeneralResult<OrderDetailsDto>> GetOrderDetailsAsync(int orderId)
        {
            var order = await _unitOfWork.Orders.GetOrderDetailsAsync(orderId);
            if (order == null)
                return GeneralResult<OrderDetailsDto>.Failure("Order not found");

            var orderDetailsDto = new OrderDetailsDto
            {
                Id = order.Id,
                UserId = order.UserId,
                Status = order.Status.ToString(),
                Subtotal = order.Subtotal,
                ShippingPrice = order.ShippingPrice,
                TotalAmount = order.TotalAmount,
                PaymentMethod = order.PaymentMethod.ToString(),
                PaymentStatus = order.PaymentStatus.ToString(),
                ShippingAddress = order.ShippingAddress,
                CustomerName = order.CustomerName,
                PhoneNumber = order.PhoneNumber,
                AreaId = order.AreaId,
                CreatedAt = order.CreatedAt,
                AreaNameEn = order.Area?.NameEn ?? string.Empty,
                AreaNameAr = order.Area?.NameAr ?? string.Empty,
                Items = order.OrderItems.Select(oi => new OrderItemDto
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product?.NameEn ?? string.Empty,
                    VariantId = oi.VariantId,
                    VariantName = oi.Variant?.NameEn,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    Note = oi.Note,
                    Extras = oi.Extras.Select(e => new OrderItemExtraDto
                    {
                        Id = e.Id,
                        ExtraId = e.ExtraId,
                        ExtraName = e.Extra?.NameEn ?? string.Empty,
                        Quantity = e.Quantity,
                        UnitPrice = e.UnitPrice
                    }).ToList()
                }).ToList()
            };

            return GeneralResult<OrderDetailsDto>.Success(orderDetailsDto, "Order details retrieved successfully");
        }

        public async Task<GeneralResult> UpdateOrderStatusAsync(int orderId, OrderStatus status)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null)
                return GeneralResult.NotFound($"Order with ID {orderId} not found");

            order.Status = status;
            await _unitOfWork.SaveChangesAsync();

            return GeneralResult.Success("Order status updated successfully");
        }

        // addd method to get all orders for a specific user will add userid from identity in controller and pass it to service then filter by user id in reposito
        public async Task<GeneralResult<IEnumerable<OrderResponseDto>>> GetUserOrdersAsync(string userId, OrderStatus? status = null)
        {
            var orders = await _unitOfWork.Orders.GetUserOrdersAsync(userId, status);

            var orderDtos = orders
                .Select(o => new OrderResponseDto
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    Status = o.Status.ToString(),
                    Subtotal = o.Subtotal,
                    ShippingPrice = o.ShippingPrice,
                    TotalAmount = o.TotalAmount,
                    PaymentMethod = o.PaymentMethod.ToString(),
                    PaymentStatus = o.PaymentStatus.ToString(),
                    ShippingAddress = o.ShippingAddress,
                    CustomerName = o.CustomerName,
                    PhoneNumber = o.PhoneNumber,
                    AreaId = o.AreaId,
                    Address = o.ShippingAddress,
                    CreatedAt = o.CreatedAt
                });

            return GeneralResult<IEnumerable<OrderResponseDto>>.Success(orderDtos, "User orders retrieved successfully");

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
            // Cash orders get CashOnDelivery status immediately;
            // Online orders start as Pending until the webhook confirms payment.
            var paymentStatus = dto.PaymentMethod == PaymentMethod.cash
                ? PaymentStatus.CashOnDelivery
                : PaymentStatus.Pending;

            return new Order
            {
                UserId = userId,
                Status = OrderStatus.Pending,
                Subtotal = subtotal,
                ShippingPrice = shippingPrice,
                TotalAmount = totalAmount,
                PaymentMethod = dto.PaymentMethod,
                PaymentStatus = paymentStatus,
                AreaId = dto.AreaId,
                CustomerName = dto.CustomerName,
                PhoneNumber = dto.PhoneNumber,
                ShippingAddress = dto.ShippingAddress
            };
        }

        #endregion
    }
}
