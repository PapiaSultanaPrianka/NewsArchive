using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface IDataAccessFactory
    {
        bool CanConnect();

        IArticleRepository GetArticleRepository();

        IRepository<Category> GetCategoryRepository();

        IUserRepository GetUserRepository();

        IRepository<Role> GetRoleRepository();

        IBookmarkRepository GetBookmarkRepository();

        IReadingHistoryRepository GetReadingHistoryRepository();
    }
}
