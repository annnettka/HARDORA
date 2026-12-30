using System.Buffers.Binary;

namespace CompZona.Api.Features.Media;

internal static class ProductImage
{
    public const int MaxBytes = 8 * 1024 * 1024;
    public const int MaxEncodedLength = ((MaxBytes + 2) / 3) * 4;

    public static string? GetExtension(string mediaType, ReadOnlySpan<byte> bytes)
    {
        return mediaType.ToLowerInvariant() switch
        {
            "image/png" when bytes.Length >= 33 &&
                bytes.StartsWith(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }) &&
                bytes.Slice(12, 4).SequenceEqual("IHDR"u8) => ".png",
            "image/jpeg" when bytes.Length >= 4 && bytes[0] == 0xff && bytes[1] == 0xd8 &&
                bytes[^2] == 0xff && bytes[^1] == 0xd9 => ".jpg",
            "image/webp" when bytes.Length >= 16 && bytes.StartsWith("RIFF"u8) &&
                bytes.Slice(8, 4).SequenceEqual("WEBP"u8) => ".webp",
            "image/gif" when bytes.Length >= 14 &&
                (bytes.StartsWith("GIF87a"u8) || bytes.StartsWith("GIF89a"u8)) => ".gif",
            "image/avif" or "application/octet-stream" when IsImageContainer(bytes, "avif"u8, "avis"u8) => ".avif",
            "image/heic" or "image/heif" or "application/octet-stream" when IsImageContainer(bytes, "heic"u8, "heix"u8) => ".heic",
            _ => null
        };
    }

    private static bool IsImageContainer(ReadOnlySpan<byte> bytes, ReadOnlySpan<byte> brand, ReadOnlySpan<byte> alternate)
    {
        if (bytes.Length < 16 || !bytes.Slice(4, 4).SequenceEqual("ftyp"u8))
            return false;

        var boxLength = BinaryPrimitives.ReadUInt32BigEndian(bytes);
        if (boxLength < 16 || boxLength > bytes.Length || boxLength > 256)
            return false;

        var major = bytes.Slice(8, 4);
        if (major.SequenceEqual(brand) || major.SequenceEqual(alternate))
            return true;

        for (var offset = 16; offset + 4 <= boxLength; offset += 4)
        {
            var compatible = bytes.Slice(offset, 4);
            if (compatible.SequenceEqual(brand) || compatible.SequenceEqual(alternate))
                return true;
        }

        return false;
    }
}
