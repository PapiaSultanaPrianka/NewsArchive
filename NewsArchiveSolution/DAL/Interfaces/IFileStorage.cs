namespace DAL.Interfaces
{
    public interface IFileStorage
    {
        bool Exists(string relativePath);

        void Save(Stream content, string relativePath);

        bool Delete(string relativePath);
    }
}
