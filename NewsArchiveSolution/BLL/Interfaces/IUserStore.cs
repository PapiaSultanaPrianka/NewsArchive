using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IUserStore
    {
        AuthUserDTO? GetUser(int userId);
    }
}
