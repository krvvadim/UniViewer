using UniViewer.Domain.Entities;
using UniViewer.Domain.Interfaces;
using UniViewer.Infrastructure.Persistence.Mappers;

namespace UniViewer.Infrastructure.Persistence;

public sealed class ConversionCacheRepository(UniViewerDbContext context) : IConversionCacheRepository
{
    public async Task<ConvertedFileCache?> FindByHashAsync(string hash, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(hash);
        var db = await context.GetConnectionAsync(ct);
        var record = await db.Table<DataModels.ConversionCacheRecord>()
            .FirstOrDefaultAsync(r => r.OriginalContentHash == hash);
        return record is null ? null : ConvertedFileCacheMapper.ToDomain(record);
    }

    public async Task AddAsync(ConvertedFileCache cache, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(cache);
        var db = await context.GetConnectionAsync(ct);
        await db.InsertAsync(ConvertedFileCacheMapper.ToRecord(cache));
    }

    public async Task<long> GetTotalCacheSizeAsync(CancellationToken ct = default)
    {
        var db = await context.GetConnectionAsync(ct);
        var records = await db.Table<DataModels.ConversionCacheRecord>().ToListAsync();
        return records.Sum(r => r.ConvertedFileSize);
    }

    public async Task ClearAllAsync(CancellationToken ct = default)
    {
        var db = await context.GetConnectionAsync(ct);
        await db.DeleteAllAsync<DataModels.ConversionCacheRecord>();
    }
}
