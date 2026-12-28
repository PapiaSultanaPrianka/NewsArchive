namespace DAL.Interfaces
{
    public interface IRepository<T> where T : class
    {
        List<T> Get();

        T? Get(int id);
    }
}
