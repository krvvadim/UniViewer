namespace UniViewer.Domain.Entities;

public class ConvertedFileCache
{
    public Guid Id { get; set; }
    public string OriginalFilePath { get; set; } = "";
    public string OriginalContentHash { get; set; } = "";
    public string ConvertedPdfPath { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
    public long ConvertedFileSize { get; set; }
}
