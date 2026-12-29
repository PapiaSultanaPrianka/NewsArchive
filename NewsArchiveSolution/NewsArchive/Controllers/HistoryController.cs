using BLL;
using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using NewsArchive.Filters;

namespace NewsArchive.Controllers
{
    [CustomAuthorize]
    public class HistoryController : AppController
    {
        private const int PageSize = 12;

        private readonly IReadingHistoryService historyService;
        private readonly IArticleLookupService lookupService;

        public HistoryController(IReadingHistoryService historyService, IArticleLookupService lookupService)
        {
            this.historyService = historyService;
            this.lookupService = lookupService;
        }

        [HttpGet("history")]
        public IActionResult Index(int page = 1)
        {
            page = PageRules.Page(page);
            var entries = historyService.Get(CurrentUserId ?? 0, page, PageSize, out var total);
            var lastPage = PageRules.Last(total, PageSize);
            if (page > lastPage)
            {
                page = lastPage;
                entries = historyService.Get(CurrentUserId ?? 0, page, PageSize, out total);
            }

            SetArticleLookups(lookupService.Build(entries.Select(e => e.Article), CurrentUserId, CurrentLanguage));
            ViewBag.Page = page;
            ViewBag.PageSize = PageSize;
            ViewBag.Total = total;
            return View(entries);
        }

        [HttpPost("history/remove")]
        public IActionResult Remove(int articleId, int page = 1)
        {
            if (historyService.Remove(CurrentUserId ?? 0, articleId))
                Flash("success", "Story removed from your reading history.");
            else
                Flash("danger", "This story is not in your reading history.");
            return RedirectToAction("Index", page > 1 ? new { page } : null);
        }

        [HttpPost("history/clear")]
        public IActionResult Clear()
        {
            historyService.Clear(CurrentUserId ?? 0);
            Flash("success", "Your reading history has been cleared.");
            return RedirectToAction("Index");
        }
    }
}
