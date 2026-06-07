using UniViewer.Domain.ValueObjects;

namespace UniViewer.Application.UseCases.OpenFile;

public sealed record OpenFileRequest(
    FilePath FilePath,
    Guid? ProjectFolderId = null,
    bool RenderHtmlAsPage = false);
