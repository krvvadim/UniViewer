using UniViewer.Domain.Entities;

namespace UniViewer.Domain.Interfaces;

public interface IProjectFolderRepository
{
    Task<IReadOnlyList<ProjectFolder>> GetAllAsync(CancellationToken ct = default);
    Task<ProjectFolder?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(ProjectFolder folder, CancellationToken ct = default);
    Task UpdateAsync(ProjectFolder folder, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
