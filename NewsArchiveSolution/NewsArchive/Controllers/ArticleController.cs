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
        private readonly IUserService userService;

        public ArticleController(IArticleService articleService, IArticleLookupService lookupService, IUserService userService)
        {
            this.articleService = articleService;
            this.lookupService = lookupService;
            this.userService = userService;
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

            SetArticleLookups(lookupService.Build(data, CurrentLanguage));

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

            SetArticleLookups(lookupService.Build([article], CurrentLanguage));
            ViewBag.Author = userService.Get(article.AuthorId);
            return View(article);
        }
    }
}
