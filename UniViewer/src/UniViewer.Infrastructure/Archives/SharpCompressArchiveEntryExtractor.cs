using SharpCompress.Archives;
using SharpCompress.Common;
using UniViewer.Application.Services;
using UniViewer.Domain.Exceptions;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.Archives;

public sealed class SharpCompressArchiveEntryExtractor : IArchiveEntryExtractor
{
    private static readonly string ExtractDir =
        Path.Combine(Path.GetTempPath(), "UniViewer", "extracted");

    public async Task<string> ExtractAsync(FilePath archivePath, string entryPath, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(entryPath);

        try
        {
            return await Task.Run(() => Extract(archivePath.Value, entryPath), ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new CorruptedArchiveException(archivePath.Value, ex);
        }
    }

    private static string Extract(string archiveFilePath, string entryPath)
    {
        Directory.CreateDirectory(ExtractDir);

        using var archive = ArchiveFactory.Open(archiveFilePath);
        var entry = archive.Entries
            .FirstOrDefault(e =>
                string.Equals(
                    (e.Key ?? "").TrimEnd('/'),
                    entryPath,
                    StringComparison.OrdinalIgnoreCase));

        if (entry is null)
            throw new FileNotFoundException($"Entry '{entryPath}' not found inside the archive.");

        var extension = Path.GetExtension(entryPath);
        var outputPath = Path.Combine(ExtractDir, $"{Guid.NewGuid():N}{extension}");

        entry.WriteToFile(outputPath, new ExtractionOptions { Overwrite = true });

        return outputPath;
    }
}
