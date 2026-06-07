using UniViewer.Domain.ValueObjects;

namespace UniViewer.Domain.Entities;

public class HistoryEntry
{
    public Guid Id { get; set; }
    public string FilePath { get; set; } = "";
    public string FileName { get; set; } = "";
    public FileType FileType { get; set; }
    public long FileSize { get; set; }
    public DateTimeOffset OpenedAt { get; set; }
    public int LastViewedPage { get; set; }
    public bool IsFavorite { get; set; }
    public Guid? ProjectFolderId { get; set; }
}
