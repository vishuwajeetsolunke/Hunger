using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Hunger.Query
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddQuery(this  IServiceCollection service, IConfiguration configuration)
        {
            service.AddScoped<HungerQueryDbContext>();
            return service;
        }
    }
}
