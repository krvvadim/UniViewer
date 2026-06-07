using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.FileHandlers;

/// <summary>
/// DjVu is rendered inside the app by djvu.js running in a MAUI HybridWebView —
/// no PDF conversion is performed, so this handler bypasses the BaseFileHandler
/// cache and just signals the navigation layer to open the WebView-based viewer.
/// </summary>
public sealed class DjvuHandler : IFileHandler
{
    public IReadOnlyCollection<FileType> SupportedTypes { get; } = [FileType.Djvu];

    public Task<RenderResult> HandleAsync(FilePath path, CancellationToken ct = default)
        => Task.FromResult(new RenderResult
        {
            SourceFile = path,
            Type = RenderType.WebView,
        });
}
