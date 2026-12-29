using DAL.EF;
using DAL.Interfaces;
using DAL.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DAL
{
    public static class DataLayerServices
    {
        public static IServiceCollection AddDataLayer(this IServiceCollection services, string connectionString, Func<IServiceProvider, string> fileRoot)
        {
            services.AddDbContext<NewsArchiveDbContext>(opt => opt.UseSqlServer(connectionString));
            services.AddScoped<IDataAccessFactory, DataAccessFactory>();
            services.AddSingleton<IFileStorage>(provider => new DiskFileStorage(fileRoot(provider)));
            return services;
        }

        public static void MigrateDataLayer(this IServiceProvider services)
        {
            using var scope = services.CreateScope();
            scope.ServiceProvider.GetRequiredService<NewsArchiveDbContext>().Database.Migrate();
        }
    }
}
