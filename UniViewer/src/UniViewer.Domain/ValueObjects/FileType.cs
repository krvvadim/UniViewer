namespace UniViewer.Domain.ValueObjects;

/// <summary>
/// Logical file type recognised by UniViewer; drives renderer and handler routing.
/// </summary>
public enum FileType
{
    Unknown,
    Pdf,
    Docx,
    LegacyDoc,
    Xlsx,
    LegacyXls,
    Csv,
    Pptx,
    Rtf,
    PlainText,
    Json,
    Xml,
    Html,
    Css,
    SourceCode,
    JpegImage,
    PngImage,
    BmpImage,
    GifImage,
    TrueTypeFont,
    Djvu,
    ZipArchive,
    RarArchive,
}
