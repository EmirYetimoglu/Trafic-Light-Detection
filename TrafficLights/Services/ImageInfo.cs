namespace TrafficLights.Services;

/// <summary>
/// Reads the format and pixel size of a JPG or PNG from its header bytes,
/// so uploads can be checked without an image library.
/// </summary>
public static class ImageInfo
{
    public static bool TryRead(byte[] data, out string contentType, out int width, out int height)
    {
        contentType = "";
        width = 0;
        height = 0;

        // PNG: 8-byte signature, then the IHDR chunk holds width and height (big-endian).
        if (data.Length >= 24 &&
            data[0] == 0x89 && data[1] == 0x50 && data[2] == 0x4E && data[3] == 0x47)
        {
            contentType = "image/png";
            width = ReadInt32BigEndian(data, 16);
            height = ReadInt32BigEndian(data, 20);
            return width > 0 && height > 0;
        }

        // JPEG: starts with FF D8; walk the segments until a start-of-frame marker.
        if (data.Length >= 4 && data[0] == 0xFF && data[1] == 0xD8)
        {
            contentType = "image/jpeg";
            var i = 2;
            while (i + 9 < data.Length)
            {
                if (data[i] != 0xFF) { i++; continue; }

                var marker = data[i + 1];
                if (marker == 0xD8 || marker == 0x01 || (marker >= 0xD0 && marker <= 0xD7) || marker == 0xFF)
                {
                    i += marker == 0xFF ? 1 : 2;
                    continue;
                }

                var segmentLength = (data[i + 2] << 8) | data[i + 3];
                var isStartOfFrame = marker >= 0xC0 && marker <= 0xCF && marker != 0xC4 && marker != 0xC8 && marker != 0xCC;
                if (isStartOfFrame)
                {
                    height = (data[i + 5] << 8) | data[i + 6];
                    width = (data[i + 7] << 8) | data[i + 8];
                    return width > 0 && height > 0;
                }

                if (segmentLength < 2) break;
                i += 2 + segmentLength;
            }
        }

        return false;
    }

    private static int ReadInt32BigEndian(byte[] data, int offset) =>
        (data[offset] << 24) | (data[offset + 1] << 16) | (data[offset + 2] << 8) | data[offset + 3];
}
