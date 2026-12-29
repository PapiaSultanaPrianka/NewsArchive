using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IUserService
    {
        UserDTO? Get(int id);

        UserDTO? GetByEmail(string? email);

        List<UserDTO> Search(string? term);

        Dictionary<int, string> GetNames(IEnumerable<int> ids);

        bool Create(UserDTO user);

        bool Update(int userId, string name, int roleId);

        bool UpdateName(int userId, string name);

        bool Delete(int id);

        bool SetAvatar(int userId, string? avatarPath, out string? previous);
    }
}
