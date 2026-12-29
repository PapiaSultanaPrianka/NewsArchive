namespace DAL.EF.Tables;

public class Bookmark
{
    public int UserId { get; set; }

    public int ArticleId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Article Article { get; set; } = null!;
}
