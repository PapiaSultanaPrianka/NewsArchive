using System.Text.RegularExpressions;
using AutoMapper;
using BLL.DTOs;
using BLL.Interfaces;
using BLL.Security;
using DAL.Interfaces;

namespace BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository userRepo;
        private readonly IMapper mapper;

        public AuthService(IDataAccessFactory factory, IMapper mapper)
        {
            userRepo = factory.GetUserRepository();
            this.mapper = mapper;
        }

        public AuthUserDTO? Authenticate(string? email, string? password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password)) return null;

            var user = userRepo.GetByEmail(email.Trim());
            if (user == null || !IsSameEmail(user.Email, email))
            {
                PasswordHasher.SimulateVerify(password);
                return null;
            }
            if (!PasswordHasher.Verify(password, user.PasswordHash, out var needsUpgrade)) return null;

            if (needsUpgrade)
            {
                user.PasswordHash = PasswordHasher.Hash(password);
                userRepo.UpdatePasswordHash(user.UserId, user.PasswordHash);
            }

            return mapper.Map<AuthUserDTO>(user);
        }

        private static bool IsSameEmail(string stored, string given) =>
            stored.Trim().ToLowerInvariant() == given.Trim().ToLowerInvariant();

        public AuthUserDTO? GetUser(int userId)
        {
            return mapper.Map<AuthUserDTO?>(userRepo.Get(userId));
        }

        public bool ChangePassword(int userId, string newPassword)
        {
            if (string.IsNullOrEmpty(newPassword) || !Regex.IsMatch(newPassword, PasswordHasher.StrongPasswordPattern)) return false;
            return userRepo.UpdatePasswordHash(userId, PasswordHasher.Hash(newPassword));
        }

        public bool VerifyPassword(int userId, string? password)
        {
            var user = userRepo.Get(userId);
            if (user == null || string.IsNullOrEmpty(password))
            {
                PasswordHasher.SimulateVerify(password);
                return false;
            }
            return PasswordHasher.Verify(password, user.PasswordHash, out _);
        }
    }
}
