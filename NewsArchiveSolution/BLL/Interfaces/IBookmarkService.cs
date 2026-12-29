using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IBookmarkService
    {
        bool Toggle(int userId, int articleId, out bool saved, bool? save = null);

        HashSet<int> GetSavedIds(int userId, IEnumerable<int> articleIds);

        List<ArticleDTO> GetSaved(int userId, int page, int pageSize, out int total);
    }
}
