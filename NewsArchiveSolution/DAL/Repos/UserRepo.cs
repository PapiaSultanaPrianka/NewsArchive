using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;
using Microsoft.Data.SqlClient;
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

        public bool Update(int userId, string name, int roleId)
        {
            using var transaction = db.Database.BeginTransaction();
            if (roleId != RoleIds.Admin && IsLastAdmin(userId)) return false;

            var updated = db.Users
                .Where(u => u.UserId == userId)
                .ExecuteUpdate(s => s.SetProperty(u => u.Name, name).SetProperty(u => u.RoleId, roleId)) > 0;
            transaction.Commit();
            return updated;
        }

        private bool IsLastAdmin(int userId)
        {
            var admins = db.Database
                .SqlQuery<int>($"SELECT UserId AS Value FROM Users WITH (UPDLOCK) WHERE RoleId = {RoleIds.Admin}")
                .ToList();
            return admins.Count == 1 && admins[0] == userId;
        }

        public bool UpdateName(int userId, string name)
        {
            return db.Users
                .Where(u => u.UserId == userId)
                .ExecuteUpdate(s => s.SetProperty(u => u.Name, name)) > 0;
        }

        public bool Delete(int id)
        {
            using var transaction = db.Database.BeginTransaction();
            if (IsLastAdmin(id)) return false;

            try
            {
                var deleted = db.Users.Where(u => u.UserId == id).ExecuteDelete() > 0;
                transaction.Commit();
                return deleted;
            }
            catch (SqlException ex) when (DbErrors.IsStillReferenced(ex))
            {
                return false;
            }
        }

        public bool UpdatePasswordHash(int userId, string passwordHash)
        {
            return db.Users
                .Where(u => u.UserId == userId)
                .ExecuteUpdate(s => s.SetProperty(u => u.PasswordHash, passwordHash)) > 0;
        }

        public bool UsesAvatar(string avatarPath)
        {
            return db.Users.Any(u => u.AvatarPath == avatarPath);
        }

        public bool UpdateAvatar(int userId, string? avatarPath, out string? previous)
        {
            var replaced = db.Database
                .SqlQuery<string?>($"UPDATE Users SET AvatarPath = {avatarPath} OUTPUT deleted.AvatarPath AS Value WHERE UserId = {userId}")
                .ToList();
            previous = replaced.FirstOrDefault();
            return replaced.Count > 0;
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
