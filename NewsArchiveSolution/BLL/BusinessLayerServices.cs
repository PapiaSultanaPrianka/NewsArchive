using BLL.Interfaces;
using BLL.Services;
using DAL;
using Microsoft.Extensions.DependencyInjection;

namespace BLL
{
    public static class BusinessLayerServices
    {
        public static IServiceCollection AddBusinessLayer(this IServiceCollection services, string connectionString, Func<IServiceProvider, string> fileRoot)
        {
            services.AddDataLayer(connectionString, fileRoot);

            services.AddScoped<IMediaService, MediaService>();
            services.AddScoped<ISystemService, SystemService>();

            return services;
        }

        public static void MigrateDatabase(this IServiceProvider services) => services.MigrateDataLayer();
    }
}
