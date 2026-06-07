using UniViewer.Domain.Entities;

namespace UniViewer.Domain.Interfaces;

public interface IConversionCacheRepository
{
    Task<ConvertedFileCache?> FindByHashAsync(string hash, CancellationToken ct = default);
    Task AddAsync(ConvertedFileCache cache, CancellationToken ct = default);
    Task<long> GetTotalCacheSizeAsync(CancellationToken ct = default);
    Task ClearAllAsync(CancellationToken ct = default);
}
