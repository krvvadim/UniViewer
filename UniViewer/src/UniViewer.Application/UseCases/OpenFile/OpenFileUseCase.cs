using UniViewer.Application.Services;
using UniViewer.Domain.Entities;
using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Application.UseCases.OpenFile;

public sealed class OpenFileUseCase(
    IFileTypeDetector detector,
    IFileHandlerRouter router,
    IHistoryRepository historyRepository)
{
    public async Task<OpenFileResult> ExecuteAsync(OpenFileRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var fileType = await detector.DetectAsync(request.FilePath, ct);

        var handler = fileType == FileType.Html && request.RenderHtmlAsPage
            ? router.GetHtmlPageHandler()
            : router.GetHandler(fileType);

        var renderResult = await handler.HandleAsync(request.FilePath, ct);

        var entryId = Guid.NewGuid();
        var fileInfo = new System.IO.FileInfo(request.FilePath.Value);

        var entry = new HistoryEntry
        {
            Id = entryId,
            FilePath = request.FilePath.Value,
            FileName = fileInfo.Name,
            FileType = fileType,
            FileSize = fileInfo.Exists ? fileInfo.Length : 0,
            OpenedAt = DateTimeOffset.UtcNow,
            ProjectFolderId = request.ProjectFolderId,
        };

        // Fire-and-forget: history insertion must not block the viewer opening.
        _ = Task.Run(async () =>
        {
            try { await historyRepository.AddAsync(entry); }
            catch (InvalidOperationException ex) { System.Diagnostics.Debug.WriteLine($"Failed to write history entry: {ex}"); }
        }, CancellationToken.None);

        return new OpenFileResult(renderResult, fileType, entryId);
    }
}
