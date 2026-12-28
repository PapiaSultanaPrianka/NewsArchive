using Microsoft.EntityFrameworkCore;

namespace DAL.EF
{
    public class NewsArchiveDbContext : DbContext
    {
        public NewsArchiveDbContext(DbContextOptions<NewsArchiveDbContext> options) : base(options)
        {
        }
    }
}
