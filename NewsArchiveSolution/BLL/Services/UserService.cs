using AutoMapper;
using BLL.DTOs;
using BLL.Interfaces;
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

        public UserDTO? Get(int id)
        {
            return mapper.Map<UserDTO?>(repo.Get(id));
        }

        public Dictionary<int, string> GetNames(IEnumerable<int> ids)
        {
            return repo.GetNames(ids);
        }
    }
}
