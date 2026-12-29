using AutoMapper;
using BLL.DTOs;
using BLL.Interfaces;
using BLL.Security;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository repo;
        private readonly IMapper mapper;

        public UserService(IDataAccessFactory factory, IMapper mapper)
        {
            repo = factory.GetUserRepository();
            this.mapper = mapper;
        }

        private static bool IsKnownRole(int roleId) =>
            roleId is AppRoles.Admin or AppRoles.Author or AppRoles.Reader;

        public UserDTO? Get(int id)
        {
            return mapper.Map<UserDTO?>(repo.Get(id));
        }

        public UserDTO? GetByEmail(string? email)
        {
            return mapper.Map<UserDTO?>(repo.GetByEmail(email?.Trim()));
        }

        public List<UserDTO> Search(string? term)
        {
            var users = mapper.Map<List<UserDTO>>(repo.Get());
            if (string.IsNullOrWhiteSpace(term)) return users;

            term = term.Trim().Normalize();
            return users
                .Where(u => u.Name.Normalize().Contains(term, StringComparison.OrdinalIgnoreCase) ||
                            u.Email.Contains(term, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public Dictionary<int, string> GetNames(IEnumerable<int> ids)
        {
            return repo.GetNames(ids);
        }

        public bool Create(UserDTO user)
        {
            if (!IsKnownRole(user.RoleId) || string.IsNullOrWhiteSpace(user.PasswordHash)) return false;

            return repo.Create(new User
            {
                Name = user.Name.Trim(),
                Email = user.Email.Trim(),
                PasswordHash = PasswordHasher.Hash(user.PasswordHash),
                RoleId = user.RoleId,
                CreatedAt = SiteClock.Now
            });
        }

        public bool Update(int userId, string name, int roleId)
        {
            return IsKnownRole(roleId) && repo.Update(userId, name.Trim(), roleId);
        }

        public bool UpdateName(int userId, string name)
        {
            return repo.UpdateName(userId, name.Trim());
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }

        public bool SetAvatar(int userId, string? avatarPath, out string? previous)
        {
            return repo.UpdateAvatar(userId, avatarPath, out previous);
        }
    }
}
