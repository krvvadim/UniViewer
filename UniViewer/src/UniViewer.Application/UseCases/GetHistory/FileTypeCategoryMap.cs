using UniViewer.Domain.ValueObjects;

namespace UniViewer.Application.UseCases.GetHistory;

/// <summary>
/// Maps a high-level <see cref="FileTypeCategory"/> bucket to the concrete
/// <see cref="FileType"/> values that belong to it. Centralised here so the
/// presentation layer doesn't reproduce the grouping rules.
/// </summary>
public static class FileTypeCategoryMap
{
    public static IReadOnlySet<FileType> Resolve(FileTypeCategory category) => category switch
    {
        FileTypeCategory.Documents     => Documents,
        FileTypeCategory.Spreadsheets  => Spreadsheets,
        FileTypeCategory.Presentations => Presentations,
        FileTypeCategory.TextAndCode   => TextAndCode,
        FileTypeCategory.Images        => Images,
        FileTypeCategory.Fonts         => Fonts,
        FileTypeCategory.Archives      => Archives,
        _                              => Empty,
    };

    private static readonly HashSet<FileType> Empty = [];

    private static readonly HashSet<FileType> Documents =
    [
        FileType.Pdf,
        FileType.Docx,
        FileType.LegacyDoc,
        FileType.Rtf,
        FileType.Djvu,
    ];

    private static readonly HashSet<FileType> Spreadsheets =
    [
        FileType.Xlsx,
        FileType.LegacyXls,
        FileType.Csv,
    ];

    private static readonly HashSet<FileType> Presentations =
    [
        FileType.Pptx,
    ];

    private static readonly HashSet<FileType> TextAndCode =
    [
        FileType.PlainText,
        FileType.Json,
        FileType.Xml,
        FileType.Html,
        FileType.Css,
        FileType.SourceCode,
    ];

    private static readonly HashSet<FileType> Images =
    [
        FileType.JpegImage,
        FileType.PngImage,
        FileType.BmpImage,
        FileType.GifImage,
    ];

    private static readonly HashSet<FileType> Fonts =
    [
        FileType.TrueTypeFont,
    ];

    private static readonly HashSet<FileType> Archives =
    [
        FileType.ZipArchive,
        FileType.RarArchive,
    ];
}
