namespace DAL.EF.Tables;

public class ReadingHistory
{
    public int UserId { get; set; }

    public int ArticleId { get; set; }

    public DateTime LastReadAt { get; set; }

    public int ReadCount { get; set; }

    public virtual Article Article { get; set; } = null!;
}
