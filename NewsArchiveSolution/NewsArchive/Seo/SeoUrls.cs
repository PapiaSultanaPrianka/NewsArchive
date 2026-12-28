using BLL.Interfaces;
using Microsoft.Extensions.Options;

namespace NewsArchive.Seo
{
    public class SeoUrls
    {
        private readonly SiteOptions site;
        private readonly IHttpContextAccessor accessor;
        private readonly IMediaService media;

        public SeoUrls(IOptions<SiteOptions> site, IHttpContextAccessor accessor, IMediaService media)
        {
            this.site = site.Value;
            this.accessor = accessor;
            this.media = media;
        }

        public string BaseUrl
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(site.BaseUrl))
                    return site.BaseUrl.TrimEnd('/');

                var request = accessor.HttpContext?.Request;
                return request == null ? string.Empty : $"{request.Scheme}://{request.Host}{request.PathBase}";
            }
        }

        public static string ArticlePath(int id, string? slug) =>
            string.IsNullOrEmpty(slug) ? $"/news/{id}" : $"/news/{id}/{Uri.EscapeDataString(slug)}";

        public static string Article(BLL.DTOs.ArticleDTO article) =>
            UiLanguage.WithLanguage(ArticlePath(article.ArticleId, article.Slug), article.LanguageCode);

        public static string Page(string path) => UiLanguage.WithLanguage(path, UiLanguage.Current);

        public string? Image(string? path)
        {
            if (path == null || !media.IsAvailable(path)) return null;
            if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || path.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) return path;

            var trimmed = path.TrimStart('~').TrimStart('/');
            return "/" + string.Join('/', trimmed.Split('/').Select(Uri.EscapeDataString));
        }

        public string Absolute(string? path)
        {
            if (string.IsNullOrEmpty(path)) return BaseUrl + "/";
            if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || path.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) return path;
            return BaseUrl + (path.StartsWith('/') ? path : "/" + path);
        }

        public string AbsoluteImage(string? image) => Absolute(image ?? site.DefaultImage);
    }
}
