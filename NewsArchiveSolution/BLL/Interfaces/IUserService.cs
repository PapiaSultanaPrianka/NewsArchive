using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IUserService
    {
        UserDTO? Get(int id);

        Dictionary<int, string> GetNames(IEnumerable<int> ids);
    }
}
