using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface IReadingHistoryRepository
    {
        bool Record(int userId, int articleId, DateTime readAt);

        void Trim(int userId, int keep);

        List<ReadingHistory> GetEntries(int userId, int page, int pageSize, out int total);

        bool Remove(int userId, int articleId);

        void Clear(int userId);
    }
}
