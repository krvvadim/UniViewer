using UniViewer.Domain.ValueObjects;

namespace UniViewer.Application.Services;

public interface IArchiveEntryExtractor
{
    /// <summary>
    /// Extracts a single archive entry into a temporary file and returns the
    /// path to the extracted copy.
    /// </summary>
    Task<string> ExtractAsync(FilePath archivePath, string entryPath, CancellationToken ct = default);
}
