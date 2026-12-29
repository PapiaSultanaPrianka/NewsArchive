using BLL.Interfaces;
using BLL.Mapping;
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
            services.AddAutoMapper(typeof(MappingProfile));

            services.AddScoped<IArticleService, ArticleService>();
            services.AddScoped<IArticleLookupService, ArticleLookupService>();
            services.AddScoped<IBookmarkService, BookmarkService>();
            services.AddScoped<IReadingHistoryService, ReadingHistoryService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserStore, AuthService>();
            services.AddScoped<IMediaService, MediaService>();
            services.AddScoped<ISystemService, SystemService>();

            return services;
        }

        public static void MigrateDatabase(this IServiceProvider services) => services.MigrateDataLayer();
    }
}
