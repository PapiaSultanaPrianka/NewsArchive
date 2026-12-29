using System.Buffers.Binary;

namespace BLL
{
    public static class ImageHeader
    {
        public static bool TryRead(ReadOnlySpan<byte> data, out string extension, out int width, out int height)
        {
            extension = string.Empty;
            width = height = 0;
            if (data.Length < 30) return false;

            if (data[..8].SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }))
            {
                if (!data[12..16].SequenceEqual("IHDR"u8)) return false;
                extension = ".png";
                width = BinaryPrimitives.ReadInt32BigEndian(data[16..]);
                height = BinaryPrimitives.ReadInt32BigEndian(data[20..]);
            }
            else if (data[..6].SequenceEqual("GIF87a"u8) || data[..6].SequenceEqual("GIF89a"u8))
            {
                extension = ".gif";
                width = BinaryPrimitives.ReadUInt16LittleEndian(data[6..]);
                height = BinaryPrimitives.ReadUInt16LittleEndian(data[8..]);
            }
            else if (data[..4].SequenceEqual("RIFF"u8) && data[8..12].SequenceEqual("WEBP"u8))
            {
                extension = ".webp";
                ReadWebp(data, out width, out height);
            }
            else if (data[0] == 0xFF && data[1] == 0xD8)
            {
                extension = ".jpg";
                ReadJpeg(data, out width, out height);
            }
            return width > 0 && height > 0;
        }

        private static void ReadWebp(ReadOnlySpan<byte> data, out int width, out int height)
        {
            width = height = 0;
            var kind = data[12..16];
            if (kind.SequenceEqual("VP8 "u8) && data[23..26].SequenceEqual(new byte[] { 0x9D, 0x01, 0x2A }))
            {
                width = BinaryPrimitives.ReadUInt16LittleEndian(data[26..]) & 0x3FFF;
                height = BinaryPrimitives.ReadUInt16LittleEndian(data[28..]) & 0x3FFF;
            }
            else if (kind.SequenceEqual("VP8L"u8) && data[20] == 0x2F)
            {
                var bits = BinaryPrimitives.ReadUInt32LittleEndian(data[21..]);
                width = (int)(bits & 0x3FFF) + 1;
                height = (int)((bits >> 14) & 0x3FFF) + 1;
            }
            else if (kind.SequenceEqual("VP8X"u8))
            {
                width = (data[24] | data[25] << 8 | data[26] << 16) + 1;
                height = (data[27] | data[28] << 8 | data[29] << 16) + 1;
            }
        }

        private static void ReadJpeg(ReadOnlySpan<byte> data, out int width, out int height)
        {
            width = height = 0;
            var position = 2;
            while (position + 9 <= data.Length && data[position] == 0xFF)
            {
                var marker = data[position + 1];
                if (marker == 0xFF)
                {
                    position++;
                    continue;
                }
                if (marker is >= 0xC0 and <= 0xCF and not (0xC4 or 0xC8 or 0xCC))
                {
                    height = BinaryPrimitives.ReadUInt16BigEndian(data[(position + 5)..]);
                    width = BinaryPrimitives.ReadUInt16BigEndian(data[(position + 7)..]);
                    return;
                }
                if (marker is 0xD8 or 0xD9 or 0xDA) return;
                position += 2 + BinaryPrimitives.ReadUInt16BigEndian(data[(position + 2)..]);
            }
        }
    }
}
