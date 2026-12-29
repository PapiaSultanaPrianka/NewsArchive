using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;
using DAL.Repos;

namespace DAL
{
    public class DataAccessFactory : IDataAccessFactory
    {
        private readonly NewsArchiveDbContext db;

        public DataAccessFactory(NewsArchiveDbContext db)
        {
            this.db = db;
        }

        public bool CanConnect() => db.Database.CanConnect();

        public IArticleRepository GetArticleRepository() => new ArticleRepo(db);

        public IRepository<Category> GetCategoryRepository() => new Repository<Category>(db);

        public IUserRepository GetUserRepository() => new UserRepo(db);

        public IRepository<Role> GetRoleRepository() => new Repository<Role>(db);

        public IBookmarkRepository GetBookmarkRepository() => new BookmarkRepo(db);

        public IReadingHistoryRepository GetReadingHistoryRepository() => new ReadingHistoryRepo(db);
    }
}
