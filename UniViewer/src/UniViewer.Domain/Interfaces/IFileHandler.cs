using UniViewer.Domain.ValueObjects;

namespace UniViewer.Domain.Interfaces;

public interface IFileHandler
{
    IReadOnlyCollection<FileType> SupportedTypes { get; }
    Task<RenderResult> HandleAsync(FilePath path, CancellationToken ct = default);
}
