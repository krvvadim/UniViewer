using UniViewer.Domain.ValueObjects;

namespace UniViewer.Application.UseCases.OpenFile;

public sealed record OpenFileResult(
    RenderResult RenderResult,
    FileType FileType,
    Guid HistoryEntryId);
