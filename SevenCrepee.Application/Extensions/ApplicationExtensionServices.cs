using FluentValidation;
using FluentValidation.AspNetCore;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using SevenCrepee.Application.Abstraction;
using SevenCrepee.Application.Servises;
using SevenCrepee.Application.DTOs;
using SevenCrepee.Application.Validators;

namespace SevenCrepee.Application.Extensions
{
    public static class ApplicationExtensionServices
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Explicitly register validators
            services.AddScoped<IValidator<CreateCategoryDto>, CreateCategoryValidator>();
            services.AddScoped<IValidator<UpdateCategoryDto>, UpdateCategoryValidator>();
            services.AddScoped<IValidator<ConfirmEmailDto>, ConfirmEmailValidator>();
            services.AddScoped<IValidator<LoginRequest>, LoginRequestValidator>();

            services.AddScoped<IValidator<RegisterRequest>, RegisterRequestValidator>();
            services.AddScoped<IValidator<ForgetPasswordRequest>, ForgetPasswordRequestValidator>();
            services.AddScoped<IValidator<ResetPasswordRequest>, ResetPasswordRequestValidator>();
            services.AddScoped<IValidator<CreateAreaDto>, CreateAreaValidator>();
            services.AddScoped<IValidator<UpdateAreaDto>, UpdateAreaValidator>();
            services.AddScoped<IValidator<PlaceOrderDto>, PlaceOrderValidator>();
            services.AddScoped<IValidator<CreateProductDto>, CreateProductValidator>();
            services.AddScoped<IValidator<UpdateProductDto>, UpdateProductValidator>();
            services.AddScoped<IValidator<CreateProductVariantDto>, CreateProductVariantValidator>();
            services.AddScoped<IValidator<UpdateProductVariantDto>, UpdateProductVariantValidator>();
            services.AddScoped<IValidator<AddToCartRequest>, AddToCartRequestValidator>();
            services.AddScoped<IValidator<UpdateCartItemRequest>, UpdateCartItemRequestValidator>();
            services.AddScoped<IValidator<CreateExtraDto>, CreateExtraValidator>();
            services.AddScoped<IValidator<UpdateExtraDto>, UpdateExtraValidator>();

            // Register services
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IAreaService, AreaService>();
            services.AddScoped<IOrderPricingService, OrderPricingService>();
            services.AddScoped<IOrderMappingService, OrderMappingService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IExtraService, ExtraService>();
            services.AddScoped<ICartService, CartService>();

            // Mapster configuration
            var config = TypeAdapterConfig.GlobalSettings;
            config.Scan(Assembly.GetExecutingAssembly());
            services.AddSingleton(config);
            services.AddScoped<IMapper, ServiceMapper>();

            return services;
        }
    }
}
