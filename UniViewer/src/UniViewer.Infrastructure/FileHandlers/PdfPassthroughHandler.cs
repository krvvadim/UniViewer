using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.FileHandlers;

public sealed class PdfPassthroughHandler : IFileHandler
{
    public IReadOnlyCollection<FileType> SupportedTypes { get; } = [FileType.Pdf];

    public Task<RenderResult> HandleAsync(FilePath path, CancellationToken ct = default)
        => Task.FromResult(new RenderResult
        {
            SourceFile = path,
            Type = RenderType.Pdf,
            PdfPath = path.Value,
        });
}
