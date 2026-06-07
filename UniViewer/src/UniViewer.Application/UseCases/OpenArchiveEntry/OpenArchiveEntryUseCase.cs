using UniViewer.Application.Services;
using UniViewer.Application.UseCases.OpenFile;
using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Application.UseCases.OpenArchiveEntry;

public sealed class OpenArchiveEntryUseCase(
    IArchiveEntryExtractor extractor,
    IFileTypeDetector detector,
    IFileHandlerRouter router)
{
    public async Task<OpenFileResult> ExecuteAsync(
        OpenArchiveEntryRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var extractedPath = await extractor.ExtractAsync(request.ArchivePath, request.EntryPath, ct);
        var filePath = FilePath.Create(extractedPath);
        var fileType = await detector.DetectAsync(filePath, ct);
        var handler = router.GetHandler(fileType);
        var renderResult = await handler.HandleAsync(filePath, ct);

        return new OpenFileResult(renderResult, fileType, Guid.NewGuid());
    }
}
