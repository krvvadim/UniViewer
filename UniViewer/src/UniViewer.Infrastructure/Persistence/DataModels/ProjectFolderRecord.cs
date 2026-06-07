using SQLite;

namespace UniViewer.Infrastructure.Persistence.DataModels;

[Table("ProjectFolders")]
public sealed class ProjectFolderRecord
{
    [PrimaryKey]
    public Guid Id { get; set; }

    public string Name { get; set; } = "";
    public long CreatedAtTicks { get; set; }
    public string ColorHex { get; set; } = "#0066CC";
}
