namespace SevenCrepee.Presentaion.Extensions
{
    public static class PresentaionServiceExtensions
    {

        public static IServiceCollection AddPresentaion(this IServiceCollection services)
        {
            // Register presentation layer services here
            // For example, if you have MediatR handlers, you can register them like this:
            // services.AddMediatR(typeof(Startup).Assembly);

            services.AddSwaggerGen();
            services.AddEndpointsApiExplorer();
            return services;
        }
    }
}
