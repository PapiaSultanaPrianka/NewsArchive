using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Dictionary<int, string> GetNames(IEnumerable<int> ids);
    }
}
