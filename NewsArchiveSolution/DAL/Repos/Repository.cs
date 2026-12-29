using DAL.EF;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repos
{
    internal class Repository<T> : IRepository<T> where T : class
    {
        protected readonly NewsArchiveDbContext db;

        public Repository(NewsArchiveDbContext db)
        {
            this.db = db;
        }

        public List<T> Get()
        {
            return db.Set<T>().AsNoTracking().ToList();
        }

        public virtual T? Get(int id)
        {
            return db.Set<T>().Find(id);
        }
    }
}
