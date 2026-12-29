using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IArticleService
    {
        List<ArticleDTO> GetPublished(string language, int page, int pageSize, out int total);

        ArticleDTO? GetPublished(int id);
    }
}
