using System.Security.Cryptography;
using UniViewer.Domain.Exceptions;
using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.FileHandlers;

public abstract class BaseFileHandler(IConversionCacheRepository cacheRepository) : IFileHandler
{
    public abstract IReadOnlyCollection<FileType> SupportedTypes { get; }

    public async Task<RenderResult> HandleAsync(FilePath path, CancellationToken ct = default)
    {
        var contentHash = await ComputeHashAsync(path.Value, ct);
        // Cache slot is keyed by both content and handler — the same source file
        // can be rendered differently by different handlers (e.g. HTML as web
        // page vs HTML as source code) and each rendering needs its own slot.
        var hash = $"{contentHash}_{GetType().Name}";

        var cached = await cacheRepository.FindByHashAsync(hash, ct);
        if (cached is not null && File.Exists(cached.ConvertedPdfPath))
        {
            return new RenderResult
            {
                SourceFile = path,
                Type = RenderType.Pdf,
                PdfPath = cached.ConvertedPdfPath,
            };
        }

        var outputDir = GetOutputDirectory();
        Directory.CreateDirectory(outputDir);
        var outputPath = Path.Combine(outputDir, $"{hash}.pdf");

        try
        {
            // Syncfusion DocIO/XlsIO/PresentationRenderer conversions are
            // synchronous and CPU-bound. Run them on the thread pool so
            // opening a large file does not freeze the UI thread.
            await Task.Run(() => ConvertToPdfAsync(path, outputPath, ct), ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new FileConversionException(path.Value, GetFileType(path), ex.Message, ex);
        }

        var fileInfo = new FileInfo(outputPath);
        await cacheRepository.AddAsync(new Domain.Entities.ConvertedFileCache
        {
            Id = Guid.NewGuid(),
            OriginalFilePath = path.Value,
            OriginalContentHash = hash,
            ConvertedPdfPath = outputPath,
            CreatedAt = DateTimeOffset.UtcNow,
            ConvertedFileSize = fileInfo.Exists ? fileInfo.Length : 0,
        }, ct);

        return new RenderResult
        {
            SourceFile = path,
            Type = RenderType.Pdf,
            PdfPath = outputPath,
        };
    }

    protected abstract Task ConvertToPdfAsync(FilePath path, string outputPath, CancellationToken ct);

    private static async Task<string> ComputeHashAsync(string filePath, CancellationToken ct)
    {
        await using var stream = File.OpenRead(filePath);
        var bytes = await SHA256.HashDataAsync(stream, ct);
        return Convert.ToHexString(bytes).ToUpperInvariant();
    }

    private static string GetOutputDirectory()
        => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "UniViewer", "converted");

    private static FileType GetFileType(FilePath path)
    {
        var ext = Path.GetExtension(path.Value).ToUpperInvariant();
        return ext switch
        {
            ".DOCX" => FileType.Docx,
            ".XLSX" => FileType.Xlsx,
            ".PPTX" => FileType.Pptx,
            ".TXT" or ".LOG" or ".MD" => FileType.PlainText,
            ".JPG" or ".JPEG" => FileType.JpegImage,
            ".PNG" => FileType.PngImage,
            _ => FileType.Unknown,
        };
    }
}
