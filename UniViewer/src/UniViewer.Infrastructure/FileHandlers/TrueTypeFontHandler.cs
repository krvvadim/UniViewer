using System.Diagnostics.CodeAnalysis;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using UniViewer.Application.Services;
using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.FileHandlers;

/// <summary>
/// Renders a font preview for TrueType / OpenType files: alphabet, digits and
/// a pangram in several sizes — the same kind of specimen sheet that font
/// managers display, packaged as a PDF so it flows through the universal viewer.
/// </summary>
public sealed class TrueTypeFontHandler(
    IConversionCacheRepository cacheRepository,
    IEmbeddedFontProvider fontProvider)
    : BaseFileHandler(cacheRepository)
{
    private static readonly float[] PreviewSizes = [10f, 14f, 18f, 24f, 32f, 48f];
    private const string Pangram = "The quick brown fox jumps over the lazy dog 0123456789";
    private const string CyrillicPangram = "Жебракують філософи при ґанку церкви в Гадячі";
    private const float Margin = 40f;

    public override IReadOnlyCollection<FileType> SupportedTypes { get; } = [FileType.TrueTypeFont];

    [SuppressMessage("Design", "CA1031:Do not catch general exception types",
        Justification = "Font-loading failures from Syncfusion surface as varied exception types; we degrade gracefully to the bundled JetBrainsMono font.")]
    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope",
        Justification = "Font streams must outlive PdfDocument.Save(); we collect them and dispose deterministically at method exit.")]
    //protected override async Task ConvertToPdfAsync(FilePath path, string outputPath, CancellationToken ct)
    //{
    //    var userFontBytes = await File.ReadAllBytesAsync(path.Value, ct);
    //    var fallbackFontBytes = await fontProvider.GetMonospaceFontBytesAsync(ct);

    //    using var pdfDocument = new PdfDocument();
    //    // PdfTrueTypeFont keeps a reference to the underlying stream until the
    //    // PDF is serialised; disposing the streams inside the size loop is unsafe.
    //    var keepAliveStreams = new List<MemoryStream>(PreviewSizes.Length + 2);
    //    try
    //    {
    //        // Title and label fonts use the bundled JetBrainsMono so a Cyrillic
    //        // file name (or any Unicode character) renders correctly regardless
    //        // of what the user-supplied font happens to contain.
    //        var titleStream = new MemoryStream(fallbackFontBytes, writable: false);
    //        keepAliveStreams.Add(titleStream);
    //        PdfFont titleFont = new PdfTrueTypeFont(titleStream, 18f);

    //        var labelStream = new MemoryStream(fallbackFontBytes, writable: false);
    //        keepAliveStreams.Add(labelStream);
    //        PdfFont labelFont = new PdfTrueTypeFont(labelStream, 8f);

    //        var page = pdfDocument.Pages.Add();
    //        page.Graphics.DrawString(Path.GetFileName(path.Value), titleFont, PdfBrushes.Black, Margin, Margin);

    //        float y = Margin + 30f;
    //        float maxWidth = page.GetClientSize().Width - Margin * 2;

    //        foreach (var size in PreviewSizes)
    //        {
    //            PdfFont font;
    //            try
    //            {
    //                var fontStream = new MemoryStream(userFontBytes, writable: false);
    //                keepAliveStreams.Add(fontStream);
    //                font = new PdfTrueTypeFont(fontStream, size);
    //            }
    //            catch (Exception)
    //            {
    //                // The user's font is malformed or unsupported by Syncfusion —
    //                // fall back to JetBrainsMono so the page is still useful
    //                // (the label still says "Npt", just rendered in the fallback face).
    //                var fallbackStream = new MemoryStream(fallbackFontBytes, writable: false);
    //                keepAliveStreams.Add(fallbackStream);
    //                font = new PdfTrueTypeFont(fallbackStream, size);
    //            }

    //            page.Graphics.DrawString($"{size:0}pt", labelFont, PdfBrushes.Gray, Margin, y);
    //            y += 12f;

    //            page.Graphics.DrawString(Pangram, font, PdfBrushes.Black,
    //                new Syncfusion.Drawing.RectangleF(Margin, y, maxWidth, size + 6f),
    //                new PdfStringFormat());
    //            y += size + 8f;

    //            page.Graphics.DrawString(CyrillicPangram, font, PdfBrushes.Black,
    //                new Syncfusion.Drawing.RectangleF(Margin, y, maxWidth, size + 6f),
    //                new PdfStringFormat());
    //            y += size + 16f;

    //            if (y + size + 40f > page.GetClientSize().Height - Margin)
    //            {
    //                page = pdfDocument.Pages.Add();
    //                y = Margin;
    //            }
    //        }

    //        await using var output = File.Create(outputPath);
    //        pdfDocument.Save(output);
    //    }
    //    finally
    //    {
    //        foreach (var stream in keepAliveStreams)
    //            await stream.DisposeAsync();
    //    }
    //}

    protected override async Task ConvertToPdfAsync(FilePath path, string outputPath, CancellationToken ct)
    {
        var userFontBytes = await File.ReadAllBytesAsync(path.Value, ct);
        var fallbackFontBytes = await fontProvider.GetMonospaceFontBytesAsync(ct);

        using var pdfDocument = new PdfDocument();
        var keepAliveStreams = new List<MemoryStream>(PreviewSizes.Length + 2);

        try
        {
            var titleStream = new MemoryStream(fallbackFontBytes, writable: false);
            keepAliveStreams.Add(titleStream);
            PdfFont titleFont = new PdfTrueTypeFont(titleStream, 18f);

            var labelStream = new MemoryStream(fallbackFontBytes, writable: false);
            keepAliveStreams.Add(labelStream);
            PdfFont labelFont = new PdfTrueTypeFont(labelStream, 8f);

            var page = pdfDocument.Pages.Add();
            page.Graphics.DrawString(Path.GetFileName(path.Value), titleFont, PdfBrushes.Black, Margin, Margin);

            float y = Margin + 40f;
            float maxWidth = page.GetClientSize().Width - Margin * 2;
            float pageBottomLimit = page.GetClientSize().Height - Margin;

            // НАЛАШТУВАННЯ ФОРМАТУ ТЕКСТУ (КРИТИЧНО ДЛЯ СИНКФ'ЮЖН)
            var stringFormat = new PdfStringFormat
            {
                WordWrap = PdfWordWrapType.Word, // Дозволяємо перенос слів, якщо текст задовгий
                SubSuperScript = PdfSubSuperScript.None
            };

            foreach (var size in PreviewSizes)
            {
                PdfFont font;
                try
                {
                    var fontStream = new MemoryStream(userFontBytes, writable: false);
                    keepAliveStreams.Add(fontStream);
                    font = new PdfTrueTypeFont(fontStream, size);

                    // КРИТИЧНА ПЕРЕВІРКА: Перевіряємо, чи Syncfusion взагалі бачить цей шрифт.
                    // Якщо повернулася нульова ширина або біда з метриками — кидаємо exception, щоб піти в catch
                    var testSize = font.MeasureString("Test", stringFormat);
                    if (testSize.Width <= 0 || testSize.Height <= 0)
                    {
                        throw new InvalidOperationException("Font rendering failed for this size.");
                    }
                }
                catch (Exception)
                {
                    // Якщо користувацький шрифт зламався на 32pt чи 48pt — 
                    // плавно відкочуємося до JetBrainsMono, і сторінка не буде порожньою!
                    var fallbackStream = new MemoryStream(fallbackFontBytes, writable: false);
                    keepAliveStreams.Add(fallbackStream);
                    font = new PdfTrueTypeFont(fallbackStream, size);
                }

                // Далі йде твій стандартний прорахунок розмірів та малювання...
                var engSize = font.MeasureString(Pangram, maxWidth, stringFormat);
                var cyrSize = font.MeasureString(CyrillicPangram, maxWidth, stringFormat);

                float requiredHeightForBlock = 12f + engSize.Height + 8f + cyrSize.Height + 20f;

                if (y + requiredHeightForBlock > pageBottomLimit)
                {
                    page = pdfDocument.Pages.Add();
                    y = Margin;
                }

                page.Graphics.DrawString($"{size:0}pt", labelFont, PdfBrushes.Gray, Margin, y);
                y += 14f;

                page.Graphics.DrawString(Pangram, font, PdfBrushes.Black,
                    new Syncfusion.Drawing.RectangleF(Margin, y, maxWidth, engSize.Height + 4f),
                    stringFormat);
                y += engSize.Height + 10f;

                page.Graphics.DrawString(CyrillicPangram, font, PdfBrushes.Black,
                    new Syncfusion.Drawing.RectangleF(Margin, y, maxWidth, cyrSize.Height + 4f),
                    stringFormat);
                y += cyrSize.Height + 20f;
            }

            await using var output = File.Create(outputPath);
            pdfDocument.Save(output);
        }
        finally
        {
            foreach (var stream in keepAliveStreams)
                await stream.DisposeAsync();
        }
    }
}
