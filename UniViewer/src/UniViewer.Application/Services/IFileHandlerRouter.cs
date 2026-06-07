using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Application.Services;

public interface IFileHandlerRouter
{
    IFileHandler GetHandler(FileType type);

    /// <summary>
    /// Returns the renderer that converts HTML into a Word-style rendered web
    /// page (DocIO pipeline). The default mapping for <see cref="FileType.Html"/>
    /// is source-code highlighting; this hook lets callers opt into the page
    /// rendering when the user explicitly asks for it.
    /// </summary>
    IFileHandler GetHtmlPageHandler();
}
