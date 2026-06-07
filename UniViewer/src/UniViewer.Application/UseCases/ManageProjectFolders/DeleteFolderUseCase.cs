using UniViewer.Domain.Interfaces;

namespace UniViewer.Application.UseCases.ManageProjectFolders;

public sealed class DeleteFolderUseCase(
    IProjectFolderRepository folderRepository,
    IHistoryRepository historyRepository)
{
    public async Task ExecuteAsync(Guid folderId, CancellationToken ct = default)
    {
        // Detach every history entry from the folder before removing it so the
        // entries do not end up referencing a missing folder id.
        var entries = await historyRepository.GetByFolderAsync(folderId, ct);
        foreach (var entry in entries)
        {
            entry.ProjectFolderId = null;
            await historyRepository.UpdateAsync(entry, ct);
        }

        await folderRepository.DeleteAsync(folderId, ct);
    }
}
