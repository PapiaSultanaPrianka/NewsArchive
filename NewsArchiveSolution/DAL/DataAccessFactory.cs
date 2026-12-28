using DAL.EF;
using DAL.Interfaces;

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
    }
}
