using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IAuthService : IUserStore
    {
        AuthUserDTO? Authenticate(string? email, string? password);
    }
}
