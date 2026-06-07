using UniViewer.Domain.Entities;
using UniViewer.Infrastructure.Persistence.DataModels;

namespace UniViewer.Infrastructure.Persistence.Mappers;

internal static class ProjectFolderMapper
{
    public static ProjectFolder ToDomain(ProjectFolderRecord r) => new()
    {
        Id = r.Id,
        Name = r.Name,
        CreatedAt = new DateTimeOffset(r.CreatedAtTicks, TimeSpan.Zero),
        ColorHex = r.ColorHex,
    };

    public static ProjectFolderRecord ToRecord(ProjectFolder f) => new()
    {
        Id = f.Id,
        Name = f.Name,
        CreatedAtTicks = f.CreatedAt.UtcTicks,
        ColorHex = f.ColorHex,
    };
}
