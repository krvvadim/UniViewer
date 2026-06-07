using UniViewer.Domain.Entities;
using UniViewer.Domain.Interfaces;

namespace UniViewer.Application.UseCases.ManageProjectFolders;

public sealed class CreateFolderUseCase(IProjectFolderRepository repository)
{
    public async Task<ProjectFolder> ExecuteAsync(
        string name,
        string colorHex,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(colorHex);

        var folder = new ProjectFolder
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            ColorHex = colorHex,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        await repository.AddAsync(folder, ct);
        return folder;
    }
}
