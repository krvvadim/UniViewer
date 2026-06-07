using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.FileTypeDetection;

internal static class FileTypeRegistry
{
    private static readonly Dictionary<string, FileType> ExtensionMap =
        new(StringComparer.OrdinalIgnoreCase)
        {
            [".pdf"]   = FileType.Pdf,

            [".docx"]  = FileType.Docx,
            [".dotx"]  = FileType.Docx,
            [".docm"]  = FileType.Docx,
            [".dotm"]  = FileType.Docx,
            [".doc"]   = FileType.LegacyDoc,
            [".dot"]   = FileType.LegacyDoc,
            [".rtf"]   = FileType.Rtf,

            [".xlsx"]  = FileType.Xlsx,
            [".xlsm"]  = FileType.Xlsx,
            [".xltx"]  = FileType.Xlsx,
            [".xltm"]  = FileType.Xlsx,
            [".xls"]   = FileType.LegacyXls,
            [".xlt"]   = FileType.LegacyXls,
            [".csv"]   = FileType.Csv,

            [".pptx"]  = FileType.Pptx,
            [".potx"]  = FileType.Pptx,
            [".ppsx"]  = FileType.Pptx,
            [".pptm"]  = FileType.Pptx,

            [".txt"]   = FileType.PlainText,
            [".log"]   = FileType.PlainText,
            [".md"]    = FileType.PlainText,
            [".ini"]   = FileType.PlainText,
            [".conf"]  = FileType.PlainText,

            [".json"]  = FileType.Json,
            [".xml"]   = FileType.Xml,
            [".html"]  = FileType.Html,
            [".htm"]   = FileType.Html,
            [".css"]   = FileType.Css,

            [".cs"]    = FileType.SourceCode,
            [".js"]    = FileType.SourceCode,
            [".ts"]    = FileType.SourceCode,
            [".jsx"]   = FileType.SourceCode,
            [".tsx"]   = FileType.SourceCode,
            [".py"]    = FileType.SourceCode,
            [".java"]  = FileType.SourceCode,
            [".cpp"]   = FileType.SourceCode,
            [".c"]     = FileType.SourceCode,
            [".h"]     = FileType.SourceCode,
            [".hpp"]   = FileType.SourceCode,
            [".kt"]    = FileType.SourceCode,
            [".swift"] = FileType.SourceCode,
            [".rb"]    = FileType.SourceCode,
            [".go"]    = FileType.SourceCode,
            [".rs"]    = FileType.SourceCode,
            [".php"]   = FileType.SourceCode,
            [".sql"]   = FileType.SourceCode,

            [".jpg"]   = FileType.JpegImage,
            [".jpeg"]  = FileType.JpegImage,
            [".jfif"]  = FileType.JpegImage,
            [".png"]   = FileType.PngImage,
            [".bmp"]   = FileType.BmpImage,
            [".gif"]   = FileType.GifImage,

            [".ttf"]   = FileType.TrueTypeFont,
            [".otf"]   = FileType.TrueTypeFont,

            [".djvu"]  = FileType.Djvu,
            [".djv"]   = FileType.Djvu,

            [".zip"]   = FileType.ZipArchive,
            [".rar"]   = FileType.RarArchive,
        };

    public static FileType Resolve(string extension)
        => ExtensionMap.TryGetValue(extension, out var type) ? type : FileType.Unknown;
}
