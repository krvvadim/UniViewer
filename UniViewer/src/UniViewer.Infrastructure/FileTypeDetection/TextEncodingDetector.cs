using System.Text;

namespace UniViewer.Infrastructure.FileTypeDetection;

public sealed class TextEncodingDetector
{
    public static Encoding DetectEncoding(byte[] header)
    {
        ArgumentNullException.ThrowIfNull(header);

        if (header.Length >= 3 && header[0] == 0xEF && header[1] == 0xBB && header[2] == 0xBF)
            return Encoding.UTF8;

        if (header.Length >= 2 && header[0] == 0xFF && header[1] == 0xFE)
            return Encoding.Unicode; // UTF-16 LE

        if (header.Length >= 2 && header[0] == 0xFE && header[1] == 0xFF)
            return Encoding.BigEndianUnicode; // UTF-16 BE

        // Try treating the buffer as UTF-8 without a BOM.
        if (IsValidUtf8(header))
            return Encoding.UTF8;

        // Fallback for legacy Cyrillic plain-text files without a BOM.
        return Encoding.GetEncoding("windows-1251");
    }

    private static bool IsValidUtf8(byte[] data)
    {
        int i = 0;
        while (i < data.Length)
        {
            byte b = data[i];
            int extraBytes;

            if (b < 0x80) { i++; continue; }
            else if (b < 0xC2) return false;
            else if (b < 0xE0) extraBytes = 1;
            else if (b < 0xF0) extraBytes = 2;
            else if (b < 0xF5) extraBytes = 3;
            else return false;

            for (int j = 1; j <= extraBytes; j++)
            {
                if (i + j >= data.Length) return true; // incomplete tail; assume UTF-8.
                if ((data[i + j] & 0xC0) != 0x80) return false;
            }
            i += 1 + extraBytes;
        }
        return true;
    }
}
