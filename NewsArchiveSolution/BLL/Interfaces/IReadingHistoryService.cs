using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IReadingHistoryService
    {
        void Record(int userId, int articleId);

        List<ReadingHistoryEntryDTO> Get(int userId, int page, int pageSize, out int total);

        bool Remove(int userId, int articleId);

        void Clear(int userId);
    }
}
