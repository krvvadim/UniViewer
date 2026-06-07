using UniViewer.Domain.ValueObjects;

namespace UniViewer.Domain.Interfaces;

public interface IFileTypeDetector
{
    Task<FileType> DetectAsync(FilePath path, CancellationToken ct = default);
}
