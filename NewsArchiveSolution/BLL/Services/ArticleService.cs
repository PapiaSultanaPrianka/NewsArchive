using AutoMapper;
using BLL.DTOs;
using BLL.Interfaces;
using DAL.Interfaces;

namespace BLL.Services
{
    public class ArticleService : IArticleService
    {
        private readonly IArticleRepository repo;
        private readonly IMapper mapper;

        public ArticleService(IDataAccessFactory factory, IMapper mapper)
        {
            repo = factory.GetArticleRepository();
            this.mapper = mapper;
        }

        public List<ArticleDTO> GetPublished(string language, int page, int pageSize, out int total)
        {
            return mapper.Map<List<ArticleDTO>>(repo.GetPublished(AppLanguages.Normalize(language), PageRules.Page(page), PageRules.Size(pageSize), out total));
        }

        public ArticleDTO? GetPublished(int id)
        {
            return mapper.Map<ArticleDTO?>(repo.GetPublished(id));
        }
    }
}
