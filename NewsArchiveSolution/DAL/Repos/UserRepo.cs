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

        public bool Create(User user)
        {
            db.Users.Add(user);
            try
            {
                return db.SaveChanges() > 0;
            }
            catch (DbUpdateException ex) when (DbErrors.IsDuplicateKey(ex))
            {
                db.ChangeTracker.Clear();
                return false;
            }
        }

        public bool UpdateName(int userId, string name)
        {
            return db.Users
                .Where(u => u.UserId == userId)
                .ExecuteUpdate(s => s.SetProperty(u => u.Name, name)) > 0;
        }

        public bool UpdatePasswordHash(int userId, string passwordHash)
        {
            return db.Users
                .Where(u => u.UserId == userId)
                .ExecuteUpdate(s => s.SetProperty(u => u.PasswordHash, passwordHash)) > 0;
        }

        public User? GetByEmail(string? email)
        {
            if (string.IsNullOrEmpty(email)) return null;
            return db.Users.AsNoTracking().FirstOrDefault(u => u.Email == email);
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
