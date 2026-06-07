namespace UniViewer.Domain.ValueObjects;

public enum RenderType
{
    Pdf,
    ArchiveTree,
    WebView,
}

public sealed record RenderResult
{
    public required FilePath SourceFile { get; init; }
    public required RenderType Type { get; init; }
    public string? PdfPath { get; init; }
}
