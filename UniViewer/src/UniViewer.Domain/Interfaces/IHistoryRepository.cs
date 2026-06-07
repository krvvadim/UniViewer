using UniViewer.Domain.Entities;

namespace UniViewer.Domain.Interfaces;

public interface IHistoryRepository
{
    Task<IReadOnlyList<HistoryEntry>> GetAllAsync(CancellationToken ct = default);
    Task<HistoryEntry?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<HistoryEntry>> GetByFolderAsync(Guid folderId, CancellationToken ct = default);
    Task AddAsync(HistoryEntry entry, CancellationToken ct = default);
    Task UpdateAsync(HistoryEntry entry, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task ClearAllAsync(CancellationToken ct = default);
}
