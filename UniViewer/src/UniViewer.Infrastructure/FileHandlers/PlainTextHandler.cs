using System.Diagnostics.CodeAnalysis;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using UniViewer.Application.Services;
using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;
using UniViewer.Infrastructure.FileTypeDetection;

namespace UniViewer.Infrastructure.FileHandlers;

public sealed class PlainTextHandler(
    IConversionCacheRepository cacheRepository,
    IEmbeddedFontProvider fontProvider)
    : BaseFileHandler(cacheRepository)
{
    private const float FontSize = 10f;
    private const float LineHeight = 14f;
    private const float Margin = 40f;

    public override IReadOnlyCollection<FileType> SupportedTypes { get; } = [FileType.PlainText];

    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope",
        Justification = "PdfTrueTypeFont must outlive PdfDocument.Save(); its backing MemoryStream is disposed when the method returns.")]
    protected override async Task ConvertToPdfAsync(FilePath path, string outputPath, CancellationToken ct)
    {
        var headerBytes = await ReadHeaderBytesAsync(path.Value, ct);
        var encoding = TextEncodingDetector.DetectEncoding(headerBytes);
        var text = await File.ReadAllTextAsync(path.Value, encoding, ct);
        var lines = text.ReplaceLineEndings("\n").Split('\n');

        var fontBytes = await fontProvider.GetMonospaceFontBytesAsync(ct);

        using var pdfDocument = new PdfDocument();
        await using var fontStream = new MemoryStream(fontBytes, writable: false);
        var font = new PdfTrueTypeFont(fontStream, FontSize);
        var brush = PdfBrushes.Black;

        PdfPage page = pdfDocument.Pages.Add();
        float pageWidth = page.GetClientSize().Width - Margin * 2;
        float y = Margin;

        foreach (var line in lines)
        {
            if (y + LineHeight > page.GetClientSize().Height - Margin)
            {
                page = pdfDocument.Pages.Add();
                y = Margin;
            }

            if (!string.IsNullOrEmpty(line))
                page.Graphics.DrawString(line, font, brush,
                    new Syncfusion.Drawing.RectangleF(Margin, y, pageWidth, LineHeight),
                    new PdfStringFormat());

            y += LineHeight;
        }

        await using var output = File.Create(outputPath);
        pdfDocument.Save(output);
    }

    private static async Task<byte[]> ReadHeaderBytesAsync(string filePath, CancellationToken ct)
    {
        await using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        var buf = new byte[512];
        int read = await fs.ReadAsync(buf.AsMemory(0, 512), ct);
        return read < 512 ? buf[..read] : buf;
    }
}
