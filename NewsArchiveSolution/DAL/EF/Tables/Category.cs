namespace DAL.EF.Tables;

public class Category
{
    public int CategoryId { get; set; }

    public string Name { get; set; } = null!;

    public string? NameBn { get; set; }
}
