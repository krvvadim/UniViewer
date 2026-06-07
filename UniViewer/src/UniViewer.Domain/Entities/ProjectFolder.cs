namespace UniViewer.Domain.Entities;

public class ProjectFolder
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
    public string ColorHex { get; set; } = "#0066CC";
}
