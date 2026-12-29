using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IMediaService
    {
        bool IsAvailable(string? path);

        MediaUploadResultDTO SaveAvatar(Stream content, long length);

        bool DeleteAvatarIfUnused(string? path);
    }
}
