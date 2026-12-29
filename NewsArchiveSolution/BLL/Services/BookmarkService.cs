using AutoMapper;
using BLL.DTOs;
using BLL.Interfaces;
using DAL.Interfaces;

namespace BLL.Services
{
    public class BookmarkService : IBookmarkService
    {
        public const int MaxBookmarks = 500;

        private readonly IBookmarkRepository repo;
        private readonly IArticleRepository articleRepo;
        private readonly IMapper mapper;

        public BookmarkService(IDataAccessFactory factory, IMapper mapper)
        {
            repo = factory.GetBookmarkRepository();
            articleRepo = factory.GetArticleRepository();
            this.mapper = mapper;
        }

        public bool Toggle(int userId, int articleId, out bool saved, bool? save = null)
        {
            var exists = repo.Exists(userId, articleId);
            saved = save ?? !exists;
            if (saved == exists) return true;

            if (!saved)
            {
                repo.Remove(userId, articleId);
                return true;
            }

            saved = articleRepo.IsPublished(articleId)
                && repo.Count(userId) < MaxBookmarks
                && repo.Add(userId, articleId, SiteClock.Now);
            return saved;
        }

        public HashSet<int> GetSavedIds(int userId, IEnumerable<int> articleIds)
        {
            return repo.GetArticleIds(userId, articleIds);
        }

        public List<ArticleDTO> GetSaved(int userId, int page, int pageSize, out int total)
        {
            return mapper.Map<List<ArticleDTO>>(repo.GetArticles(userId, PageRules.Page(page), PageRules.Size(pageSize), out total));
        }
    }
}
