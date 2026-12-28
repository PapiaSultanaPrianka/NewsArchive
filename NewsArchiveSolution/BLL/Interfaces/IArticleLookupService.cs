using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IArticleLookupService
    {
        ArticleLookupsDTO Build(IEnumerable<ArticleDTO> articles, string language);
    }
}
