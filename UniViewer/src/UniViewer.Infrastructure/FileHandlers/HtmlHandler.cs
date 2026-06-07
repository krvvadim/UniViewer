using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.FileHandlers;

/// <summary>
/// Renders HTML as a rendered web page rather than as source: DocIO parses it
/// as a Word document and the same renderer used for DOCX produces the PDF.
/// The textual / syntax-highlighted view is available through
/// <see cref="SourceCodeHandler"/> — the router decides which one to invoke.
/// </summary>
public sealed class HtmlHandler(IConversionCacheRepository cacheRepository)
    : BaseFileHandler(cacheRepository)
{
    public override IReadOnlyCollection<FileType> SupportedTypes { get; } = [FileType.Html];

    protected override async Task ConvertToPdfAsync(FilePath path, string outputPath, CancellationToken ct)
    {
        await using var htmlStream = File.OpenRead(path.Value);
        using var wordDocument = new WordDocument(htmlStream, FormatType.Html);
        using var renderer = new DocIORenderer();
        using var pdfDocument = renderer.ConvertToPDF(wordDocument);
        await using var output = File.Create(outputPath);
        pdfDocument.Save(output);
    }
}
