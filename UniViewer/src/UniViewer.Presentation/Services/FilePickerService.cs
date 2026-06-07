using UniViewer.Application.Services;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Presentation.Services;

public sealed class FilePickerService : IFilePickerService
{
    private static readonly FilePickerFileType AllFilesType = new(
        new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            { DevicePlatform.Android, ["*/*"] },
        });

    public async Task<FilePath?> PickAsync(CancellationToken ct = default)
    {
        var result = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = Resources.Strings.AppResources.PickFileTitle,
            FileTypes = AllFilesType,
        });

        if (result is null) return null;

        // Each pick lands in its own subdirectory: preserves the original
        // filename for the history list while avoiding collisions when the
        // user opens two files with the same name.
        var subDir = Path.Combine(FileSystem.CacheDirectory, "incoming", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(subDir);
        var destPath = Path.Combine(subDir, result.FileName);

        await using var source = await result.OpenReadAsync();
        await using var dest = File.Create(destPath);
        await source.CopyToAsync(dest, ct);

        return FilePath.Create(destPath);
    }
}
