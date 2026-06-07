using System.Globalization;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Presentation.Converters;

/// <summary>
/// Maps a <see cref="FileType"/> to a Material Icons glyph code so list rows
/// can show a representative icon for the file.
/// </summary>
public sealed class FileTypeToIconConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is FileType type ? GlyphFor(type) : "";

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();

    private static string GlyphFor(FileType type) => type switch
    {
        FileType.Pdf or FileType.Djvu                          => "",
        FileType.Docx or FileType.LegacyDoc or FileType.Rtf    => "",
        FileType.Xlsx or FileType.LegacyXls or FileType.Csv    => "",
        FileType.Pptx                                          => "",
        FileType.PlainText                                     => "",
        FileType.Json or FileType.Xml
            or FileType.Html or FileType.Css
            or FileType.SourceCode                             => "",
        FileType.JpegImage or FileType.PngImage
            or FileType.BmpImage or FileType.GifImage          => "",
        FileType.TrueTypeFont                                  => "",
        FileType.ZipArchive or FileType.RarArchive             => "",
        _                                                      => "",
    };
}

/// <summary>
/// Maps a <see cref="FileType"/> to a short label suitable for badges and chips.
/// </summary>
public sealed class FileTypeToDisplayConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is FileType type ? DisplayFor(type) : "FILE";

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();

    private static string DisplayFor(FileType type) => type switch
    {
        FileType.Pdf          => "PDF",
        FileType.Docx         => "DOCX",
        FileType.LegacyDoc    => "DOC",
        FileType.Rtf          => "RTF",
        FileType.Xlsx         => "XLSX",
        FileType.LegacyXls    => "XLS",
        FileType.Csv          => "CSV",
        FileType.Pptx         => "PPTX",
        FileType.PlainText    => "TXT",
        FileType.Json         => "JSON",
        FileType.Xml          => "XML",
        FileType.Html         => "HTML",
        FileType.Css          => "CSS",
        FileType.SourceCode   => "CODE",
        FileType.JpegImage    => "JPG",
        FileType.PngImage     => "PNG",
        FileType.BmpImage     => "BMP",
        FileType.GifImage     => "GIF",
        FileType.TrueTypeFont => "TTF",
        FileType.Djvu         => "DJVU",
        FileType.ZipArchive   => "ZIP",
        FileType.RarArchive   => "RAR",
        _                     => "FILE",
    };
}
