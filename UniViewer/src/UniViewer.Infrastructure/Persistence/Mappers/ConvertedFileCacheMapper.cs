using UniViewer.Domain.Entities;
using UniViewer.Infrastructure.Persistence.DataModels;

namespace UniViewer.Infrastructure.Persistence.Mappers;

internal static class ConvertedFileCacheMapper
{
    public static ConvertedFileCache ToDomain(ConversionCacheRecord r) => new()
    {
        Id = r.Id,
        OriginalFilePath = r.OriginalFilePath,
        OriginalContentHash = r.OriginalContentHash,
        ConvertedPdfPath = r.ConvertedPdfPath,
        CreatedAt = new DateTimeOffset(r.CreatedAtTicks, TimeSpan.Zero),
        ConvertedFileSize = r.ConvertedFileSize,
    };

    public static ConversionCacheRecord ToRecord(ConvertedFileCache c) => new()
    {
        Id = c.Id,
        OriginalFilePath = c.OriginalFilePath,
        OriginalContentHash = c.OriginalContentHash,
        ConvertedPdfPath = c.ConvertedPdfPath,
        CreatedAtTicks = c.CreatedAt.UtcTicks,
        ConvertedFileSize = c.ConvertedFileSize,
    };
}
