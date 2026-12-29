using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repos
{
    internal sealed class ArticleRepo : IArticleRepository
    {
        private readonly NewsArchiveDbContext db;

        public ArticleRepo(NewsArchiveDbContext db)
        {
            this.db = db;
        }

        private IQueryable<Article> Published()
        {
            return db.Articles.AsNoTracking().Where(a => a.StatusId == ArticleStatusIds.Published);
        }

        public List<Article> GetPublished(string language, int page, int pageSize, out int total)
        {
            var query = Published().Where(a => a.LanguageCode == language);
            total = query.Count();
            return query.OrderByDescending(a => a.PublishDate).ThenByDescending(a => a.ArticleId)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();
        }

        public Article? GetPublished(int id)
        {
            return Published().FirstOrDefault(a => a.ArticleId == id);
        }

        public bool IsPublished(int articleId)
        {
            return Published().Any(a => a.ArticleId == articleId);
        }
    }
}
