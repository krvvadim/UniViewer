using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.FileTypeDetection;

public sealed class HybridFileTypeDetector : IFileTypeDetector
{
    private const int HeaderReadSize = 512;

    private static readonly HashSet<FileType> ZipFamilyTypes =
    [
        FileType.ZipArchive,
        FileType.Docx,
        FileType.Xlsx,
        FileType.Pptx,
    ];

    public async Task<FileType> DetectAsync(FilePath path, CancellationToken ct = default)
    {
        if (!File.Exists(path.Value))
            return FileType.Unknown;

        var header = await ReadHeaderAsync(path.Value, ct);
        var typeByExt = ExtensionDetector.Detect(path);
        var typeByBytes = MagicBytesDetector.Detect(header);

        // ZIP signature is shared with OOXML, so look inside the archive to
        // tell DOCX/XLSX/PPTX apart from a plain ZIP container.
        if (typeByBytes == FileType.ZipArchive || ZipFamilyTypes.Contains(typeByExt))
        {
            var ooxmlType = await OoxmlDistinguisher.DistinguishAsync(path, ct);
            if (ooxmlType != FileType.Unknown)
                return ooxmlType;

            // Genuine ZIP archive confirmed by the leading bytes.
            if (typeByBytes == FileType.ZipArchive)
                return FileType.ZipArchive;
        }

        if (typeByBytes.HasValue && typeByBytes != FileType.Unknown)
            return typeByBytes.Value;

        if (typeByExt != FileType.Unknown)
            return typeByExt;

        return FileType.Unknown;
    }

    private static async Task<byte[]> ReadHeaderAsync(string filePath, CancellationToken ct)
    {
        await using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        var buffer = new byte[HeaderReadSize];
        int read = await fs.ReadAsync(buffer.AsMemory(0, HeaderReadSize), ct);
        return read < HeaderReadSize ? buffer[..read] : buffer;
    }
}
