using UniViewer.Domain.Entities;
using UniViewer.Domain.ValueObjects;
using UniViewer.Infrastructure.Persistence.DataModels;

namespace UniViewer.Infrastructure.Persistence.Mappers;

internal static class HistoryEntryMapper
{
    public static HistoryEntry ToDomain(HistoryEntryRecord r) => new()
    {
        Id = r.Id,
        FilePath = r.FilePath,
        FileName = r.FileName,
        FileType = (FileType)r.FileTypeValue,
        FileSize = r.FileSize,
        OpenedAt = new DateTimeOffset(r.OpenedAtTicks, TimeSpan.Zero),
        LastViewedPage = r.LastViewedPage,
        IsFavorite = r.IsFavorite,
        ProjectFolderId = r.ProjectFolderId is not null ? Guid.Parse(r.ProjectFolderId) : null,
    };

    public static HistoryEntryRecord ToRecord(HistoryEntry e) => new()
    {
        Id = e.Id,
        FilePath = e.FilePath,
        FileName = e.FileName,
        FileTypeValue = (int)e.FileType,
        FileSize = e.FileSize,
        OpenedAtTicks = e.OpenedAt.UtcTicks,
        LastViewedPage = e.LastViewedPage,
        IsFavorite = e.IsFavorite,
        ProjectFolderId = e.ProjectFolderId?.ToString(),
    };
}
