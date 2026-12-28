using BLL.Interfaces;
using DAL.Interfaces;

namespace BLL.Services
{
    public class MediaService : IMediaService
    {
        private readonly IFileStorage storage;

        public MediaService(IFileStorage storage)
        {
            this.storage = storage;
        }

        public bool IsAvailable(string? path)
        {
            if (string.IsNullOrWhiteSpace(path)) return false;
            return IsExternal(path) || storage.Exists(path.TrimStart('~').TrimStart('/'));
        }

        private static bool IsExternal(string path) =>
            path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || path.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
    }
}
