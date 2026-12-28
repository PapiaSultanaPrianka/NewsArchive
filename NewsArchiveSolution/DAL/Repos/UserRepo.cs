using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repos
{
    internal sealed class UserRepo : Repository<User>, IUserRepository
    {
        public UserRepo(NewsArchiveDbContext db) : base(db)
        {
        }

        public override User? Get(int id)
        {
            return db.Users.AsNoTracking().FirstOrDefault(u => u.UserId == id);
        }

        public Dictionary<int, string> GetNames(IEnumerable<int> ids)
        {
            var idList = ids.Distinct().ToList();
            return db.Users.AsNoTracking()
                .Where(u => idList.Contains(u.UserId))
                .ToDictionary(u => u.UserId, u => u.Name);
        }
    }
}
