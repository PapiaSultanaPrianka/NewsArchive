using BLL.DTOs;
using BLL.Interfaces;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace BLL.Services
{
    public class ArticleLookupService : IArticleLookupService
    {
        private readonly IRepository<Category> sectionRepo;
        private readonly IUserService userService;

        public ArticleLookupService(IDataAccessFactory factory, IUserService userService)
        {
            sectionRepo = factory.GetCategoryRepository();
            this.userService = userService;
        }

        private static string LocalName(Category section, string language) =>
            language == AppLanguages.Bangla && !string.IsNullOrWhiteSpace(section.NameBn) ? section.NameBn : section.Name;

        public ArticleLookupsDTO Build(IEnumerable<ArticleDTO> articles, string language)
        {
            var list = articles.ToList();
            return new ArticleLookupsDTO
            {
                AuthorNames = userService.GetNames(list.Select(a => a.AuthorId)),
                SectionNames = sectionRepo.Get().ToDictionary(c => c.CategoryId, c => LocalName(c, language))
            };
        }
    }
}
