namespace BLL.DTOs
{
    public class UserDTO
    {
        public int UserId { get; set; }

        public string Name { get; set; } = null!;

        public string? AvatarPath { get; set; }
    }
}
