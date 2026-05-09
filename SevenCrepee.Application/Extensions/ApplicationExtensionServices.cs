using FluentValidation;
using FluentValidation.AspNetCore;
using Mapster;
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
            services.AddScoped<IValidator<CreateAreaDto>, CreateAreaValidator>();
            services.AddScoped<IValidator<UpdateAreaDto>, UpdateAreaValidator>();
            services.AddScoped<IValidator<PlaceOrderDto>, PlaceOrderValidator>();

            // Register services
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IAreaService, AreaService>();
            services.AddScoped<IOrderPricingService, OrderPricingService>();
            services.AddScoped<IOrderMappingService, OrderMappingService>();

            // Mapster configuration
            var config = TypeAdapterConfig.GlobalSettings;
            config.Scan(Assembly.GetExecutingAssembly());

            return services;
        }
    }
}
