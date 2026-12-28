using BLL.Interfaces;
using BLL.Services;
using DAL;
using Microsoft.Extensions.DependencyInjection;

namespace BLL
{
    public static class BusinessLayerServices
    {
        public static IServiceCollection AddBusinessLayer(this IServiceCollection services, string connectionString)
        {
            services.AddDataLayer(connectionString);

            services.AddScoped<ISystemService, SystemService>();

            return services;
        }

        public static void MigrateDatabase(this IServiceProvider services) => services.MigrateDataLayer();
    }
}
