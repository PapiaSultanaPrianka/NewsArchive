using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IUserService
    {
        UserDTO? Get(int id);

        UserDTO? GetByEmail(string? email);

        Dictionary<int, string> GetNames(IEnumerable<int> ids);

        bool Create(UserDTO user);

        bool UpdateName(int userId, string name);
    }
}
