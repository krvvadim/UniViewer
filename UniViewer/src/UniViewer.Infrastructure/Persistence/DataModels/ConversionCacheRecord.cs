using SQLite;

namespace UniViewer.Infrastructure.Persistence.DataModels;

[Table("ConversionCache")]
public sealed class ConversionCacheRecord
{
    [PrimaryKey]
    public Guid Id { get; set; }

    public string OriginalFilePath { get; set; } = "";

    [Indexed]
    public string OriginalContentHash { get; set; } = "";

    public string ConvertedPdfPath { get; set; } = "";
    public long CreatedAtTicks { get; set; }
    public long ConvertedFileSize { get; set; }
}
