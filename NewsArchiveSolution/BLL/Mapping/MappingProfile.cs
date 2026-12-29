using AutoMapper;
using BLL.DTOs;
using BLL.Security;
using DAL.EF.Tables;

namespace BLL.Mapping
{
    public class MappingProfile : Profile
    {
        public const int MaxDepth = 3;

        public MappingProfile()
        {
            CreateMap<Article, ArticleDTO>().MaxDepth(MaxDepth);
            CreateMap<ReadingHistory, ReadingHistoryEntryDTO>().MaxDepth(MaxDepth);
            CreateMap<Role, RoleDTO>().MaxDepth(MaxDepth);
            CreateMap<User, UserDTO>()
                .MaxDepth(MaxDepth)
                .ForMember(d => d.PasswordHash, o => o.Ignore())
                .ForMember(d => d.ConfPassword, o => o.Ignore());
            CreateMap<User, AuthUserDTO>()
                .MaxDepth(MaxDepth)
                .ForMember(d => d.RoleName, o => o.MapFrom(s => AppRoles.Name(s.RoleId)))
                .ForMember(d => d.SecurityStamp, o => o.MapFrom(s => PasswordHasher.Stamp(s.PasswordHash)));
        }
    }
}
