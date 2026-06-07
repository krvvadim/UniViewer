using Microsoft.Extensions.DependencyInjection;
using UniViewer.Application.Services;
using UniViewer.Domain.Exceptions;
using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.FileHandlers;

/// <summary>
/// Resolves an <see cref="IFileHandler"/> for a detected <see cref="FileType"/>.
/// The map is the single point that wires logical file types to renderers.
/// </summary>
public sealed class FileHandlerRouter(IServiceProvider serviceProvider) : IFileHandlerRouter
{
    private static readonly Dictionary<FileType, Type> HandlerMap = new()
    {
        [FileType.Pdf]          = typeof(PdfPassthroughHandler),

        [FileType.Docx]         = typeof(DocxHandler),
        [FileType.LegacyDoc]    = typeof(DocxHandler),
        [FileType.Rtf]          = typeof(RtfHandler),

        [FileType.Xlsx]         = typeof(XlsxHandler),
        [FileType.LegacyXls]    = typeof(XlsxHandler),
        [FileType.Csv]          = typeof(CsvHandler),

        [FileType.Pptx]         = typeof(PptxHandler),

        [FileType.JpegImage]    = typeof(ImageHandler),
        [FileType.PngImage]     = typeof(ImageHandler),
        [FileType.BmpImage]     = typeof(ImageHandler),
        [FileType.GifImage]     = typeof(ImageHandler),

        [FileType.TrueTypeFont] = typeof(TrueTypeFontHandler),
        [FileType.Djvu]         = typeof(DjvuHandler),

        [FileType.PlainText]    = typeof(PlainTextHandler),
        //[FileType.Json]         = typeof(SourceCodeHandler),
        [FileType.Json] = typeof(PlainTextHandler),

        [FileType.Xml]          = typeof(SourceCodeHandler),
        // HTML defaults to source-code highlighting; opt into page rendering
        // via IFileHandlerRouter.GetHtmlPageHandler().
        [FileType.Html]         = typeof(SourceCodeHandler),
        [FileType.Css]          = typeof(SourceCodeHandler),
        [FileType.SourceCode]   = typeof(SourceCodeHandler),

        [FileType.ZipArchive]   = typeof(ZipArchiveHandler),
        [FileType.RarArchive]   = typeof(RarArchiveHandler),
    };

    public IFileHandler GetHandler(FileType type)
    {
        if (!HandlerMap.TryGetValue(type, out var handlerType))
            throw new UnsupportedFileTypeException($"No handler registered for file type: {type}");

        return (IFileHandler)serviceProvider.GetRequiredService(handlerType);
    }

    public IFileHandler GetHtmlPageHandler()
        => serviceProvider.GetRequiredService<HtmlHandler>();
}
