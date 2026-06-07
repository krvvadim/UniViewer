using System.IO.Compression;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.FileTypeDetection;

public sealed class OoxmlDistinguisher
{
    /// <summary>
    /// OOXML containers (DOCX/XLSX/PPTX) and plain ZIP archives all start with
    /// the same PK\x03\x04 signature; the entry list inside the archive is the
    /// only reliable way to tell them apart.
    /// </summary>
    public static async Task<FileType> DistinguishAsync(FilePath path, CancellationToken ct = default)
    {
        try
        {
            await using var stream = File.OpenRead(path.Value);
            using var zip = new ZipArchive(stream, ZipArchiveMode.Read);

            foreach (var entry in zip.Entries)
            {
                if (entry.FullName.Equals("word/document.xml", StringComparison.OrdinalIgnoreCase))
                    return FileType.Docx;

                if (entry.FullName.Equals("xl/workbook.xml", StringComparison.OrdinalIgnoreCase))
                    return FileType.Xlsx;

                if (entry.FullName.Equals("ppt/presentation.xml", StringComparison.OrdinalIgnoreCase))
                    return FileType.Pptx;
            }

            return FileType.ZipArchive;
        }
        catch (InvalidDataException)
        {
            // Not a valid ZIP container; let the caller decide how to react.
            return FileType.Unknown;
        }
    }
}
