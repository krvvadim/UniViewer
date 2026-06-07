using Syncfusion.XlsIO;
using Syncfusion.XlsIORenderer;
using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.FileHandlers;

/// <summary>
/// Renders a CSV file as a tabular PDF by importing it into an XlsIO workbook
/// and reusing the same renderer as the regular spreadsheet pipeline.
/// </summary>
public sealed class CsvHandler(IConversionCacheRepository cacheRepository)
    : BaseFileHandler(cacheRepository)
{
    public override IReadOnlyCollection<FileType> SupportedTypes { get; } = [FileType.Csv];

    protected override async Task ConvertToPdfAsync(FilePath path, string outputPath, CancellationToken ct)
    {
        using var excelEngine = new ExcelEngine();
        await using var inputStream = File.OpenRead(path.Value);
        var workbook = excelEngine.Excel.Workbooks.Open(inputStream, ExcelOpenType.CSV);
        workbook.Version = ExcelVersion.Xlsx;

        var sheet = workbook.Worksheets[0];
        // Empty CSVs would throw inside AutofitColumns when UsedRange is empty.
        if (sheet.UsedRange.Rows.Length > 0)
            sheet.UsedRange.AutofitColumns();

        var renderer = new XlsIORenderer();
        using var pdfDocument = renderer.ConvertToPDF(workbook);
        await using var output = File.Create(outputPath);
        pdfDocument.Save(output);
    }
}
