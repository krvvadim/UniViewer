using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.FileHandlers;

/// <summary>
/// Renders Word documents to PDF. <see cref="FormatType.Automatic"/> lets DocIO
/// open both modern OOXML (.docx, .docm, .dotx, .dotm) and the legacy binary
/// .doc / .dot containers without per-format branching here.
/// </summary>
public sealed class DocxHandler(IConversionCacheRepository cacheRepository)
    : BaseFileHandler(cacheRepository)
{
    public override IReadOnlyCollection<FileType> SupportedTypes { get; } =
    [
        FileType.Docx,
        FileType.LegacyDoc,
    ];

    protected override async Task ConvertToPdfAsync(FilePath path, string outputPath, CancellationToken ct)
    {
        await using var docStream = File.OpenRead(path.Value);
        using var wordDocument = new WordDocument(docStream, FormatType.Automatic);
        using var renderer = new DocIORenderer();
        using var pdfDocument = renderer.ConvertToPDF(wordDocument);
        await using var output = File.Create(outputPath);
        pdfDocument.Save(output);
    }
}
