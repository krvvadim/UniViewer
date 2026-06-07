using MimeDetective;
using MimeDetective.Definitions;
using MimeDetective.Definitions.Licensing;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.FileTypeDetection;

/// <summary>
/// Detects file type by inspecting the leading bytes of a file.
/// Combines results from Mime-Detective (large signature catalogue) with a small
/// hand-written prefix table for formats Mime-Detective does not classify reliably.
/// </summary>
public sealed class MagicBytesDetector
{
    private static readonly IContentInspector Inspector = new ContentInspectorBuilder
    {
        Definitions = new ExhaustiveBuilder
        {
            UsageType = UsageType.PersonalNonCommercial,
        }.Build(),
    }.Build();

    private const int HeaderSize = 512;

    /// <summary>
    /// Warms up the static inspector. ExhaustiveBuilder parses ~14k signatures and
    /// the first call takes a few seconds; without warmup that cost would land on
    /// the UI thread when the user opens the first file and trigger an ANR.
    /// </summary>
    public static void Warmup() => _ = Inspector;

    public static FileType? Detect(byte[] header)
    {
        ArgumentNullException.ThrowIfNull(header);

        if (header.Length == 0)
            return null;

        var custom = DetectCustomPrefix(header);
        if (custom is not null)
            return custom;

        var slice = header.Length > HeaderSize ? header[..HeaderSize] : header;
        var matches = Inspector.Inspect(slice);
        var best = matches.ByFileExtension().FirstOrDefault();

        if (best is null)
            return null;

        return best.Extension?.ToUpperInvariant() switch
        {
            "PDF"           => FileType.Pdf,
            "DOCX"          => FileType.Docx,
            "XLSX"          => FileType.Xlsx,
            "PPTX"          => FileType.Pptx,
            "DOC"           => FileType.LegacyDoc,
            "XLS"           => FileType.LegacyXls,
            "RTF"           => FileType.Rtf,
            "ZIP"           => FileType.ZipArchive,
            "RAR"           => FileType.RarArchive,
            "JPG" or "JPEG" => FileType.JpegImage,
            "PNG"           => FileType.PngImage,
            "BMP"           => FileType.BmpImage,
            "GIF"           => FileType.GifImage,
            "TTF"           => FileType.TrueTypeFont,
            "OTF"           => FileType.TrueTypeFont,
            _               => null,
        };
    }

    private static FileType? DetectCustomPrefix(byte[] header)
    {
        // DjVu: AT&T form chunk "AT&TFORM"
        if (StartsWith(header, "AT&TFORM"u8))
            return FileType.Djvu;

        // RTF: "{\\rtf"
        if (StartsWith(header, "{\\rtf"u8))
            return FileType.Rtf;

        // BMP: "BM"
        if (header.Length >= 2 && header[0] == 0x42 && header[1] == 0x4D)
            return FileType.BmpImage;

        // GIF: "GIF87a" / "GIF89a"
        if (StartsWith(header, "GIF87a"u8) || StartsWith(header, "GIF89a"u8))
            return FileType.GifImage;

        // TTF: 0x00 0x01 0x00 0x00, OTF: "OTTO", TrueType collection "ttcf"
        if (header.Length >= 4)
        {
            if (header[0] == 0x00 && header[1] == 0x01 && header[2] == 0x00 && header[3] == 0x00)
                return FileType.TrueTypeFont;
            if (StartsWith(header, "OTTO"u8) || StartsWith(header, "ttcf"u8) || StartsWith(header, "true"u8))
                return FileType.TrueTypeFont;
        }

        return null;
    }

    private static bool StartsWith(byte[] data, ReadOnlySpan<byte> prefix)
    {
        if (data.Length < prefix.Length) return false;
        for (int i = 0; i < prefix.Length; i++)
            if (data[i] != prefix[i]) return false;
        return true;
    }
}
