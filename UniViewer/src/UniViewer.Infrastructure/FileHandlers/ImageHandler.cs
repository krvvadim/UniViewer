using SkiaSharp;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.FileHandlers;

/// <summary>
/// Renders raster images (JPEG, PNG, BMP, GIF) as a single PDF page so they
/// flow through the same viewer pipeline as office documents. Syncfusion's
/// PdfBitmap only consumes JPEG/PNG, so BMP and GIF are first re-encoded to
/// PNG via SkiaSharp before being placed on the page.
/// </summary>
public sealed class ImageHandler(IConversionCacheRepository cacheRepository)
    : BaseFileHandler(cacheRepository)
{
    public override IReadOnlyCollection<FileType> SupportedTypes { get; } =
    [
        FileType.JpegImage,
        FileType.PngImage,
        FileType.BmpImage,
        FileType.GifImage,
    ];

    protected override async Task ConvertToPdfAsync(FilePath path, string outputPath, CancellationToken ct)
    {
        await using var pngStream = await ReencodeAsPngAsync(path.Value, ct);

        using var pdfDocument = new PdfDocument();
        var page = pdfDocument.Pages.Add();

        // PdfBitmap does not implement IDisposable; GC reclaims it after the method returns.
#pragma warning disable CA2000
        PdfImage image = new PdfBitmap(pngStream);
#pragma warning restore CA2000

        var pageSize = page.GetClientSize();
        float ratio = Math.Min(pageSize.Width / image.Width, pageSize.Height / image.Height);
        float drawWidth = image.Width * ratio;
        float drawHeight = image.Height * ratio;
        float x = (pageSize.Width - drawWidth) / 2f;
        float y = (pageSize.Height - drawHeight) / 2f;

        page.Graphics.DrawImage(image, x, y, drawWidth, drawHeight);

        await using var output = File.Create(outputPath);
        pdfDocument.Save(output);
    }

    private static async Task<MemoryStream> ReencodeAsPngAsync(string path, CancellationToken ct)
    {
        // SkiaSharp decodes JPG/PNG/BMP/GIF/WebP/etc into a uniform bitmap
        // surface; re-encoding as PNG yields the single format Syncfusion
        // accepts without losing image data.
        await using var source = File.OpenRead(path);
        using var data = SKData.Create(source);

        using var bitmap = SKBitmap.Decode(data)
            ?? throw new InvalidDataException("Image decoder failed to produce a bitmap.");

        var png = new MemoryStream();
        using (var image = SKImage.FromBitmap(bitmap))
        using (var encoded = image.Encode(SKEncodedImageFormat.Png, 100))
        {
            encoded.SaveTo(png);
        }

        png.Position = 0;
        ct.ThrowIfCancellationRequested();
        return png;
    }
}
