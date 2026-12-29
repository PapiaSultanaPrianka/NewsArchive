using DAL.EF;

namespace BLL
{
    public static class AppRoles
    {
        public const int Admin = RoleIds.Admin;
        public const int Reader = RoleIds.Reader;
        public const int Author = RoleIds.Author;

        public static string Name(int? roleId) => roleId switch
        {
            Admin => "Admin",
            Reader => "Reader",
            Author => "Author",
            _ => "Guest"
        };
    }
}
