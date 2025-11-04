using SmartPark.Api.Extensions;
using SmartPark.Borders.Interfaces.Services;
using SmartPark.Infrastructure.Services;

namespace SmartPark.Api.Configuration
{
    public static class CommonServicesConfiguration
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services)
        {
            services.ConfigureInMemoryDb();
            services.ConfigureValidators();
            services.ConfigureRepositories();
            services.ConfigureUseCases();

            // Serviços
            services.AddScoped<IPricingServices, PricingServices>();
            services.AddScoped<ISpotsServices, SpotsServices>();

            // Outros Serviços
            services.AddSingleton<ActionResultConverter>();

            return services;
        }
    }
}
