using DAL.EF;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DAL
{
    public static class DataLayerServices
    {
        public static IServiceCollection AddDataLayer(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<NewsArchiveDbContext>(options => options.UseSqlServer(connectionString));
            return services;
        }
    }
}
