using DAL.Interfaces;

namespace DAL.Storage
{
    internal class DiskFileStorage : IFileStorage
    {
        private readonly string root;

        public DiskFileStorage(string root)
        {
            this.root = Path.GetFullPath(root);
        }

        public bool Exists(string relativePath)
        {
            if (relativePath.Contains('\0')) return false;
            var target = FullPath(relativePath);
            return IsInside(root, target) && File.Exists(target);
        }

        public void Save(Stream content, string relativePath)
        {
            var target = UploadPath(relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            using var file = new FileStream(target, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            try
            {
                content.CopyTo(file);
                file.Flush();
            }
            catch
            {
                file.Dispose();
                File.Delete(target);
                throw;
            }
        }

        public bool Delete(string relativePath)
        {
            var target = UploadPath(relativePath);
            if (!File.Exists(target)) return false;
            File.Delete(target);
            return true;
        }

        private string UploadPath(string relativePath)
        {
            var target = FullPath(relativePath);
            if (!IsInside(Path.Combine(root, "uploads"), target))
                throw new InvalidOperationException("Files can only be stored under the uploads folder.");
            return target;
        }

        private string FullPath(string relativePath) =>
            Path.GetFullPath(Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar)));

        private static bool IsInside(string folder, string target) =>
            target.StartsWith(Path.TrimEndingDirectorySeparator(folder) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
    }
}
