using SQLite;

namespace UniViewer.Infrastructure.Persistence.DataModels;

[Table("HistoryEntries")]
public sealed class HistoryEntryRecord
{
    [PrimaryKey]
    public Guid Id { get; set; }

    [Indexed]
    public string FilePath { get; set; } = "";

    public string FileName { get; set; } = "";
    public int FileTypeValue { get; set; }
    public long FileSize { get; set; }

    [Indexed]
    public long OpenedAtTicks { get; set; }

    public int LastViewedPage { get; set; }
    public bool IsFavorite { get; set; }
    public string? ProjectFolderId { get; set; }
}
