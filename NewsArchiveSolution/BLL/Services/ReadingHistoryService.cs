using AutoMapper;
using BLL.DTOs;
using BLL.Interfaces;
using DAL.Interfaces;

namespace BLL.Services
{
    public class ReadingHistoryService : IReadingHistoryService
    {
        public const int MaxEntries = 200;

        private readonly IReadingHistoryRepository repo;
        private readonly IArticleRepository articleRepo;
        private readonly IMapper mapper;

        public ReadingHistoryService(IDataAccessFactory factory, IMapper mapper)
        {
            repo = factory.GetReadingHistoryRepository();
            articleRepo = factory.GetArticleRepository();
            this.mapper = mapper;
        }

        public void Record(int userId, int articleId)
        {
            if (articleRepo.IsPublished(articleId) && repo.Record(userId, articleId, SiteClock.Now))
                repo.Trim(userId, MaxEntries);
        }

        public List<ReadingHistoryEntryDTO> Get(int userId, int page, int pageSize, out int total)
        {
            return mapper.Map<List<ReadingHistoryEntryDTO>>(repo.GetEntries(userId, PageRules.Page(page), PageRules.Size(pageSize), out total));
        }

        public bool Remove(int userId, int articleId)
        {
            return repo.Remove(userId, articleId);
        }

        public void Clear(int userId)
        {
            repo.Clear(userId);
        }
    }
}
