namespace DAL.EF.Tables;

public class User
{
    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? AvatarPath { get; set; }

    public int RoleId { get; set; }

    public DateTime CreatedAt { get; set; }
}
