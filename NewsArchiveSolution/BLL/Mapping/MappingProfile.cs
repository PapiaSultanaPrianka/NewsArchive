using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;

namespace BLL.Mapping
{
    public class MappingProfile : Profile
    {
        public const int MaxDepth = 3;

        public MappingProfile()
        {
            CreateMap<Article, ArticleDTO>().MaxDepth(MaxDepth);
            CreateMap<User, UserDTO>().MaxDepth(MaxDepth);
        }
    }
}
