using System.Text.RegularExpressions;
using BLL.DTOs;
using BLL.Interfaces;
using DAL.Interfaces;

namespace BLL.Services
{
    public partial class MediaService : IMediaService
    {
        private const int MinImageBytes = 64;
        private const string TooLarge = "The image is too large. The limit is 2 MB.";
        private const string WrongType = "Only JPEG, PNG, WebP and GIF images can be uploaded.";
        private const string TooBig = "The image is too big. It can be up to 8192 pixels wide and high.";
        private const string NotSaved = "The picture could not be saved. Please try again.";

        private readonly IFileStorage storage;
        private readonly IUserRepository userRepo;

        public MediaService(IFileStorage storage, IDataAccessFactory factory)
        {
            this.storage = storage;
            userRepo = factory.GetUserRepository();
        }

        [GeneratedRegex(@"^/uploads/avatars/[0-9a-f]{32}\.(jpg|png|gif|webp)$", RegexOptions.CultureInvariant)]
        private static partial Regex AvatarPath();

        public bool IsAvailable(string? path)
        {
            if (string.IsNullOrWhiteSpace(path)) return false;
            return IsExternal(path) || storage.Exists(path.TrimStart('~').TrimStart('/'));
        }

        private static bool IsExternal(string path) =>
            path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || path.StartsWith("https://", StringComparison.OrdinalIgnoreCase);

        public MediaUploadResultDTO SaveAvatar(Stream content, long length)
        {
            if (length <= 0) return MediaUploadResultDTO.Fail("Choose an image to upload.");
            if (length > MediaLimits.MaxAvatarBytes) return MediaUploadResultDTO.Fail(TooLarge);

            using var buffer = new MemoryStream();
            var chunk = new byte[81920];
            int read;
            while ((read = content.Read(chunk, 0, chunk.Length)) > 0)
            {
                buffer.Write(chunk, 0, read);
                if (buffer.Length > MediaLimits.MaxAvatarBytes)
                    return MediaUploadResultDTO.Fail(TooLarge);
            }

            if (buffer.Length < MinImageBytes) return MediaUploadResultDTO.Fail(WrongType);

            if (!ImageHeader.TryRead(buffer.GetBuffer().AsSpan(0, (int)buffer.Length), out var extension, out var width, out var height))
                return MediaUploadResultDTO.Fail(WrongType);
            if (width > MediaLimits.MaxAvatarSide || height > MediaLimits.MaxAvatarSide) return MediaUploadResultDTO.Fail(TooBig);

            var relativePath = $"uploads/avatars/{Guid.NewGuid():N}{extension}";
            buffer.Position = 0;
            try
            {
                storage.Save(buffer, relativePath);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return MediaUploadResultDTO.Fail(NotSaved);
            }
            return MediaUploadResultDTO.Ok("/" + relativePath);
        }

        public bool DeleteAvatarIfUnused(string? path)
        {
            if (path == null || !AvatarPath().IsMatch(path) || userRepo.UsesAvatar(path)) return false;
            try
            {
                return storage.Delete(path.TrimStart('/'));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
