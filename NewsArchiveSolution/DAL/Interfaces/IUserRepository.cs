using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        bool Create(User user);

        bool Update(int userId, string name, int roleId);

        bool UpdateName(int userId, string name);

        bool Delete(int id);

        User? GetByEmail(string? email);

        Dictionary<int, string> GetNames(IEnumerable<int> ids);

        bool UpdatePasswordHash(int userId, string passwordHash);

        bool UpdateAvatar(int userId, string? avatarPath, out string? previous);

        bool UsesAvatar(string avatarPath);
    }
}
