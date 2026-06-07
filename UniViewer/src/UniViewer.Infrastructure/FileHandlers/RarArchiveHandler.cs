using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.FileHandlers;

public sealed class RarArchiveHandler : IFileHandler
{
    public IReadOnlyCollection<FileType> SupportedTypes { get; } = [FileType.RarArchive];

    public Task<RenderResult> HandleAsync(FilePath path, CancellationToken ct = default)
        => Task.FromResult(new RenderResult
        {
            SourceFile = path,
            Type = RenderType.ArchiveTree,
        });
}
