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

            // Register services
            services.AddScoped<ICategoryService, CategoryService>();

            // Mapster configuration
            var config = TypeAdapterConfig.GlobalSettings;
            config.Scan(Assembly.GetExecutingAssembly());

            return services;
        }
    }
}
