using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IAuthService : IUserStore
    {
        AuthUserDTO? Authenticate(string? email, string? password);

        bool ChangePassword(int userId, string newPassword);

        bool VerifyPassword(int userId, string? password);
    }
}
