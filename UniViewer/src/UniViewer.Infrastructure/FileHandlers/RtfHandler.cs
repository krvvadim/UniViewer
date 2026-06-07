using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.FileHandlers;

/// <summary>
/// Renders Rich Text Format documents to PDF via the same DocIO renderer used
/// for OOXML. <see cref="FormatType.Rtf"/> drives the parser explicitly so the
/// handler does not depend on automatic detection.
/// </summary>
public sealed class RtfHandler(IConversionCacheRepository cacheRepository)
    : BaseFileHandler(cacheRepository)
{
    public override IReadOnlyCollection<FileType> SupportedTypes { get; } = [FileType.Rtf];

    protected override async Task ConvertToPdfAsync(FilePath path, string outputPath, CancellationToken ct)
    {
        await using var docStream = File.OpenRead(path.Value);
        using var wordDocument = new WordDocument(docStream, FormatType.Rtf);
        using var renderer = new DocIORenderer();
        using var pdfDocument = renderer.ConvertToPDF(wordDocument);
        await using var output = File.Create(outputPath);
        pdfDocument.Save(output);
    }
}
