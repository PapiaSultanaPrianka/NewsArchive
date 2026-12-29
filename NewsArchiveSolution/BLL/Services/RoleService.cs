using AutoMapper;
using BLL.DTOs;
using BLL.Interfaces;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace BLL.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRepository<Role> repo;
        private readonly IMapper mapper;

        public RoleService(IDataAccessFactory factory, IMapper mapper)
        {
            repo = factory.GetRoleRepository();
            this.mapper = mapper;
        }

        public List<RoleDTO> Get()
        {
            return mapper.Map<List<RoleDTO>>(repo.Get());
        }

        public RoleDTO? Get(int id)
        {
            return mapper.Map<RoleDTO?>(repo.Get(id));
        }
    }
}
