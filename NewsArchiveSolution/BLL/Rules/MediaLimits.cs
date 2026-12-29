namespace BLL
{
    public static class MediaLimits
    {
        public const long MaxAvatarBytes = 2 * 1024 * 1024;
        public const long MaxRequestBytes = 3 * 1024 * 1024;
        public const int MaxAvatarSide = 8192;
        public const string AcceptedTypes = "image/jpeg,image/png,image/webp,image/gif";
    }
}
