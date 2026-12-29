using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface IArticleRepository
    {
        List<Article> GetPublished(string language, int page, int pageSize, out int total);

        Article? GetPublished(int id);

        bool IsPublished(int articleId);
    }
}
