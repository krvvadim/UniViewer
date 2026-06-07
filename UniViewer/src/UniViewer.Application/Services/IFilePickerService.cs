using UniViewer.Domain.ValueObjects;

namespace UniViewer.Application.Services;

public interface IFilePickerService
{
    Task<FilePath?> PickAsync(CancellationToken ct = default);
}
