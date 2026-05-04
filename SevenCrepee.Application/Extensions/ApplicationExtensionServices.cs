using FluentValidation;
using FluentValidation.AspNetCore;
using Mapster;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
namespace SevenCrepee.Application.Extensions
{
    public static class ApplicationExtensionServices
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {

            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly()); 



 
            var config = TypeAdapterConfig.GlobalSettings; 
            config.Scan(Assembly.GetExecutingAssembly());


            return services;
        }
    }
}
