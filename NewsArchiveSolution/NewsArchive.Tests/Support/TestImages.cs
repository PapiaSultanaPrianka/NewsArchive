using System.Buffers.Binary;

namespace NewsArchive.Tests.Support
{
    internal static class TestImages
    {
        private static readonly byte[] PngHeader = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 13, (byte)'I', (byte)'H', (byte)'D', (byte)'R' };

        private static byte[] Big(int value, int size)
        {
            var bytes = new byte[4];
            BinaryPrimitives.WriteInt32BigEndian(bytes, value);
            return bytes[^size..];
        }

        private static byte[] Little(int value, int size)
        {
            var bytes = new byte[4];
            BinaryPrimitives.WriteInt32LittleEndian(bytes, value);
            return bytes[..size];
        }

        private static byte[] Join(params byte[][] parts) => parts.SelectMany(p => p).Concat(new byte[100]).ToArray();

        public static byte[] Png(int width = 40, int height = 40) => Join(PngHeader, Big(width, 4), Big(height, 4));

        public static byte[] Gif(int width = 40, int height = 40) => Join("GIF89a"u8.ToArray(), Little(width, 2), Little(height, 2));

        public static byte[] Jpeg(int width = 40, int height = 40) => Join(
            new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0, 4, 1, 1, 0xFF, 0xFF, 0xC2, 0, 11, 8 }, Big(height, 2), Big(width, 2));

        public static byte[] Webp(int width = 40, int height = 40) => Join(
            "RIFF0000WEBPVP8 0000"u8.ToArray(), new byte[] { 0, 0, 0, 0x9D, 1, 0x2A }, Little(width, 2), Little(height, 2));

        public static byte[] WebpLossless(int width = 40, int height = 40) => Join(
            "RIFF0000WEBPVP8L0000"u8.ToArray(), new byte[] { 0x2F }, Little((width - 1) | ((height - 1) << 14), 4));

        public static byte[] WebpExtended(int width = 40, int height = 40) => Join(
            "RIFF0000WEBPVP8X0000"u8.ToArray(), new byte[4], Little(width - 1, 3), Little(height - 1, 3));
    }
}
