using BLL.DTOs;
using Microsoft.AspNetCore.Mvc;
using NewsArchive.Seo;

namespace NewsArchive.Controllers
{
    public abstract class AppController : Controller
    {
        protected string CurrentLanguage => UiLanguage.Current;

        protected void SetArticleLookups(ArticleLookupsDTO lookups)
        {
            ViewBag.AuthorNames = lookups.AuthorNames;
            ViewBag.SectionNames = lookups.SectionNames;
        }
    }
}
