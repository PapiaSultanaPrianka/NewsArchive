namespace BLL.DTOs
{
    public class ArticleDTO
    {
        public int ArticleId { get; set; }

        public string Title { get; set; } = null!;

        public string Slug { get; set; } = null!;

        public string Summary { get; set; } = null!;

        public string Content { get; set; } = null!;

        public DateTime PublishDate { get; set; }

        public string? ImagePath { get; set; }

        public int CategoryId { get; set; }

        public int AuthorId { get; set; }

        public string LanguageCode { get; set; } = AppLanguages.English;
    }
}
