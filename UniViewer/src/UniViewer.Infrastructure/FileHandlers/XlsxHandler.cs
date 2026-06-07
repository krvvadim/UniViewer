using Syncfusion.XlsIO;
using Syncfusion.XlsIORenderer;
using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.FileHandlers;

/// <summary>
/// Renders Excel workbooks to PDF. XlsIO auto-detects the input variant, so the
/// same handler covers OOXML (.xlsx/.xlsm/.xltx/.xltm) and legacy binary
/// .xls / .xlt files.
/// </summary>
public sealed class XlsxHandler(IConversionCacheRepository cacheRepository)
    : BaseFileHandler(cacheRepository)
{
    public override IReadOnlyCollection<FileType> SupportedTypes { get; } =
    [
        FileType.Xlsx,
        FileType.LegacyXls,
    ];

    protected override async Task ConvertToPdfAsync(FilePath path, string outputPath, CancellationToken ct)
    {
        using var excelEngine = new ExcelEngine();
        await using var inputStream = File.OpenRead(path.Value);
        var workbook = excelEngine.Excel.Workbooks.Open(inputStream);
        var renderer = new XlsIORenderer();
        using var pdfDocument = renderer.ConvertToPDF(workbook);
        await using var output = File.Create(outputPath);
        pdfDocument.Save(output);
    }
}
