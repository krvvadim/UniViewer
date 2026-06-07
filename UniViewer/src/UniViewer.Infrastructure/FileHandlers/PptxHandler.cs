using Syncfusion.Presentation;
using Syncfusion.PresentationRenderer;
using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.FileHandlers;

public sealed class PptxHandler(IConversionCacheRepository cacheRepository)
    : BaseFileHandler(cacheRepository)
{
    public override IReadOnlyCollection<FileType> SupportedTypes { get; } = [FileType.Pptx];

    protected override async Task ConvertToPdfAsync(FilePath path, string outputPath, CancellationToken ct)
    {
        await using var inputStream = File.OpenRead(path.Value);
        using var presentation = Presentation.Open(inputStream);
        presentation.PresentationRenderer = new PresentationRenderer();
        using var pdfDocument = PresentationToPdfConverter.Convert(presentation);
        await using var output = File.Create(outputPath);
        pdfDocument.Save(output);
    }
}
