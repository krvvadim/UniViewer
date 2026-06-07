using UniViewer.Domain.Entities;
using UniViewer.Domain.Interfaces;
using UniViewer.Infrastructure.Persistence.Mappers;

namespace UniViewer.Infrastructure.Persistence;

public sealed class HistoryRepository(UniViewerDbContext context) : IHistoryRepository
{
    public async Task<IReadOnlyList<HistoryEntry>> GetAllAsync(CancellationToken ct = default)
    {
        var db = await context.GetConnectionAsync(ct);
        var records = await db.Table<DataModels.HistoryEntryRecord>()
            .OrderByDescending(r => r.OpenedAtTicks)
            .ToListAsync();
        return records.Select(HistoryEntryMapper.ToDomain).ToList();
    }

    public async Task<HistoryEntry?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var db = await context.GetConnectionAsync(ct);
        var record = await db.Table<DataModels.HistoryEntryRecord>()
            .FirstOrDefaultAsync(r => r.Id == id);
        return record is null ? null : HistoryEntryMapper.ToDomain(record);
    }

    public async Task<IReadOnlyList<HistoryEntry>> GetByFolderAsync(Guid folderId, CancellationToken ct = default)
    {
        var db = await context.GetConnectionAsync(ct);
        var folderStr = folderId.ToString();
        var records = await db.Table<DataModels.HistoryEntryRecord>()
            .Where(r => r.ProjectFolderId == folderStr)
            .ToListAsync();
        return records.Select(HistoryEntryMapper.ToDomain).ToList();
    }

    public async Task AddAsync(HistoryEntry entry, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(entry);
        var db = await context.GetConnectionAsync(ct);
        await db.InsertAsync(HistoryEntryMapper.ToRecord(entry));
    }

    public async Task UpdateAsync(HistoryEntry entry, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(entry);
        var db = await context.GetConnectionAsync(ct);
        await db.UpdateAsync(HistoryEntryMapper.ToRecord(entry));
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var db = await context.GetConnectionAsync(ct);
        await db.DeleteAsync<DataModels.HistoryEntryRecord>(id);
    }

    public async Task ClearAllAsync(CancellationToken ct = default)
    {
        var db = await context.GetConnectionAsync(ct);
        await db.DeleteAllAsync<DataModels.HistoryEntryRecord>();
    }
}
