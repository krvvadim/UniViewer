using UniViewer.Domain.Interfaces;

namespace UniViewer.Application.UseCases.ManageProjectFolders;

public sealed class RenameFolderUseCase(IProjectFolderRepository repository)
{
    public async Task ExecuteAsync(Guid folderId, string newName, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(newName);

        var folder = await repository.GetByIdAsync(folderId, ct)
            ?? throw new InvalidOperationException($"Folder not found: {folderId}");

        folder.Name = newName.Trim();
        await repository.UpdateAsync(folder, ct);
    }
}
