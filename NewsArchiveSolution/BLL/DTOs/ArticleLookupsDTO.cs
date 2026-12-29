namespace BLL.DTOs
{
    public class ArticleLookupsDTO
    {
        public Dictionary<int, string> AuthorNames { get; set; } = new();

        public Dictionary<int, string> SectionNames { get; set; } = new();

        public HashSet<int>? SavedIds { get; set; }
    }
}
