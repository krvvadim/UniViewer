using UniViewer.Domain.Entities;
using UniViewer.Domain.Interfaces;
using UniViewer.Infrastructure.Persistence.Mappers;

namespace UniViewer.Infrastructure.Persistence;

public sealed class ProjectFolderRepository(UniViewerDbContext context) : IProjectFolderRepository
{
    public async Task<IReadOnlyList<ProjectFolder>> GetAllAsync(CancellationToken ct = default)
    {
        var db = await context.GetConnectionAsync(ct);
        var records = await db.Table<DataModels.ProjectFolderRecord>()
            .OrderByDescending(r => r.CreatedAtTicks)
            .ToListAsync();
        return records.Select(ProjectFolderMapper.ToDomain).ToList();
    }

    public async Task<ProjectFolder?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var db = await context.GetConnectionAsync(ct);
        var record = await db.Table<DataModels.ProjectFolderRecord>()
            .FirstOrDefaultAsync(r => r.Id == id);
        return record is null ? null : ProjectFolderMapper.ToDomain(record);
    }

    public async Task AddAsync(ProjectFolder folder, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(folder);
        var db = await context.GetConnectionAsync(ct);
        await db.InsertAsync(ProjectFolderMapper.ToRecord(folder));
    }

    public async Task UpdateAsync(ProjectFolder folder, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(folder);
        var db = await context.GetConnectionAsync(ct);
        await db.UpdateAsync(ProjectFolderMapper.ToRecord(folder));
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var db = await context.GetConnectionAsync(ct);
        await db.DeleteAsync<DataModels.ProjectFolderRecord>(id);
    }
}
