using UniViewer.Domain.Interfaces;

namespace UniViewer.Application.UseCases.ManageProjectFolders;

public sealed class AssignFileToFolderUseCase(IHistoryRepository historyRepository)
{
    public async Task ExecuteAsync(Guid historyEntryId, Guid? folderId, CancellationToken ct = default)
    {
        var entry = await historyRepository.GetByIdAsync(historyEntryId, ct)
            ?? throw new InvalidOperationException($"History entry not found: {historyEntryId}");

        entry.ProjectFolderId = folderId;
        await historyRepository.UpdateAsync(entry, ct);
    }
}
