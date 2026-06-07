using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.FileTypeDetection;

public sealed class ExtensionDetector
{
    public static FileType Detect(FilePath path)
    {
        var ext = Path.GetExtension(path.Value);
        return string.IsNullOrEmpty(ext) ? FileType.Unknown : FileTypeRegistry.Resolve(ext);
    }
}
