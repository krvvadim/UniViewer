using UniViewer.Application.DTOs;
using UniViewer.Application.Services;

namespace UniViewer.Application.UseCases.BrowseArchive;

public sealed class BrowseArchiveUseCase(IArchiveBrowser archiveBrowser)
{
    public async Task<IReadOnlyList<ArchiveEntryDto>> ExecuteAsync(
        BrowseArchiveRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return await archiveBrowser.BrowseAsync(request.ArchivePath, ct);
    }
}
