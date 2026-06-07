namespace UniViewer.Domain.ValueObjects;

public static class FileSignature
{
    public static readonly byte[] Pdf       = [0x25, 0x50, 0x44, 0x46];          // %PDF
    public static readonly byte[] Zip       = [0x50, 0x4B, 0x03, 0x04];          // PK\x03\x04
    public static readonly byte[] RarV4     = [0x52, 0x61, 0x72, 0x21, 0x1A, 0x07, 0x00];       // Rar!\x1a\x07\x00
    public static readonly byte[] RarV5     = [0x52, 0x61, 0x72, 0x21, 0x1A, 0x07, 0x01, 0x00]; // Rar!\x1a\x07\x01\x00
    public static readonly byte[] JpegSoi   = [0xFF, 0xD8, 0xFF];
    public static readonly byte[] Png       = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]; // \x89PNG\r\n\x1a\n

    public static bool StartsWith(byte[] data, byte[] signature)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(signature);

        if (data.Length < signature.Length)
            return false;

        for (int i = 0; i < signature.Length; i++)
        {
            if (data[i] != signature[i])
                return false;
        }

        return true;
    }
}
