using BLL;
using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using NewsArchive.Seo;

namespace NewsArchive.Controllers
{
    public class ArticleController : AppController
    {
        private const int PageSize = 9;

        private readonly IArticleService articleService;
        private readonly IArticleLookupService lookupService;
        private readonly IReadingHistoryService historyService;
        private readonly IUserService userService;
        private readonly ILogger<ArticleController> logger;

        public ArticleController(IArticleService articleService, IArticleLookupService lookupService, IReadingHistoryService historyService, IUserService userService, ILogger<ArticleController> logger)
        {
            this.articleService = articleService;
            this.lookupService = lookupService;
            this.historyService = historyService;
            this.userService = userService;
            this.logger = logger;
        }

        [HttpGet("", Order = 0)]
        [HttpGet("Article", Order = 1)]
        [HttpGet("Article/Index", Order = 2)]
        public IActionResult Index(int page = 1)
        {
            page = PageRules.Page(page);
            var data = articleService.GetPublished(CurrentLanguage, page, PageSize, out var total);
            var lastPage = PageRules.Last(total, PageSize);
            if (page > lastPage)
            {
                page = lastPage;
                data = articleService.GetPublished(CurrentLanguage, page, PageSize, out total);
            }

            SetArticleLookups(lookupService.Build(data, CurrentUserId, CurrentLanguage));

            ViewBag.Page = page;
            ViewBag.PageSize = PageSize;
            ViewBag.Total = total;
            return View(data);
        }

        [HttpGet("news/{id:int}/{slug?}", Order = 0)]
        [HttpGet("Article/Details/{id:int}", Order = 1)]
        public IActionResult Details(int id, string? slug)
        {
            var article = articleService.GetPublished(id);
            if (article == null) return NotFound();
            if (slug != article.Slug) return RedirectPermanent(SeoUrls.Article(article));

            RecordVisit(id);

            SetArticleLookups(lookupService.Build([article], CurrentUserId, CurrentLanguage));
            ViewBag.Author = userService.Get(article.AuthorId);
            return View(article);
        }

        private void RecordVisit(int articleId)
        {
            if (CurrentUserId is not int userId) return;
            try
            {
                historyService.Record(userId, articleId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Reading history was not saved for story {ArticleId}.", articleId);
            }
        }

        [HttpGet("news/{id:int}/saved")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult Saved(int id)
        {
            var article = articleService.GetPublished(id);
            return article == null ? NotFound() : View(article);
        }
    }
}
