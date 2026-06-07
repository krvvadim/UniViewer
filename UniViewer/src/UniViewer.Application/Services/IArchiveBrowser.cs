using UniViewer.Application.DTOs;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Application.Services;

public interface IArchiveBrowser
{
    Task<IReadOnlyList<ArchiveEntryDto>> BrowseAsync(FilePath path, CancellationToken ct = default);
}
