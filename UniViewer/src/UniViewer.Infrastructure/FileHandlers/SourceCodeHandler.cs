using System.Diagnostics.CodeAnalysis;
using System.Net;
using ColorCode;
using ColorCode.Common;
using HtmlAgilityPack;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using UniViewer.Application.Services;
using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;
using UniViewer.Infrastructure.FileTypeDetection;

namespace UniViewer.Infrastructure.FileHandlers;

public sealed class SourceCodeHandler(
    IConversionCacheRepository cacheRepository,
    IEmbeddedFontProvider fontProvider)
    : BaseFileHandler(cacheRepository)
{
    private const float FontSize = 9f;
    private const float LineHeight = 13f;
    private const float Margin = 40f;

    public override IReadOnlyCollection<FileType> SupportedTypes { get; } =
        [FileType.Json, FileType.Xml, FileType.Html, FileType.Css, FileType.SourceCode];

    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope",
        Justification = "PdfTrueTypeFont must outlive PdfDocument.Save(); its backing MemoryStream is disposed when the method returns.")]
    protected override async Task ConvertToPdfAsync(FilePath path, string outputPath, CancellationToken ct)
    {
        var headerBytes = await ReadHeaderBytesAsync(path.Value, ct);
        var encoding = TextEncodingDetector.DetectEncoding(headerBytes);
        var code = await File.ReadAllTextAsync(path.Value, encoding, ct);

        var language = ResolveLanguage(path.Value);
        var tokens = language is not null
            ? Tokenize(code, language)
            : [new ColorToken(code, "#000000")];

        var lines = SplitIntoLines(tokens);

        var fontBytes = await fontProvider.GetMonospaceFontBytesAsync(ct);

        using var pdfDocument = new PdfDocument();
        // PdfTrueTypeFont keeps a handle on its source stream until PdfDocument.Save() runs;
        // we keep one MemoryStream per loaded font alive for the whole conversion.
        await using var fontStream = new MemoryStream(fontBytes, writable: false);
        var font = new PdfTrueTypeFont(fontStream, FontSize);

        PdfPage page = pdfDocument.Pages.Add();
        float pageWidth = page.GetClientSize().Width - Margin * 2;
        float y = Margin;

        foreach (var line in lines)
        {
            if (y + LineHeight > page.GetClientSize().Height - Margin)
            {
                page = pdfDocument.Pages.Add();
                y = Margin;
            }

            float x = Margin;
            foreach (var token in line)
            {
                if (string.IsNullOrEmpty(token.Text) || x >= Margin + pageWidth)
                    continue;

                var brush = CreateBrush(token.Color);
                var (drawn, advance) = ClipToWidth(token.Text, font, x, Margin + pageWidth);
                if (!string.IsNullOrEmpty(drawn))
                    page.Graphics.DrawString(drawn, font, brush, x, y);

                x += advance;
            }

            y += LineHeight;
        }

        await using var output = File.Create(outputPath);
        pdfDocument.Save(output);
    }

    private static ILanguage? ResolveLanguage(string filePath)
    {
        var ext = Path.GetExtension(filePath).ToUpperInvariant();
        return ext switch
        {
            ".CS" => Languages.CSharp,
            ".JS" or ".JSX" => Languages.JavaScript,
            ".TS" or ".TSX" => Languages.Typescript,
            ".PY" => Languages.Python,
            ".JAVA" or ".KT" => Languages.Java,
            ".CPP" or ".CC" or ".CXX" or ".C" or ".H" or ".HPP" => Languages.Cpp,
            ".SQL" => Languages.Sql,
            ".JSON" => Languages.FindById(LanguageId.Json),
            ".XML" => Languages.Xml,
            ".HTML" or ".HTM" => Languages.Html,
            ".CSS" => Languages.Css,
            _ => null,
        };
    }

    private static List<ColorToken> Tokenize(string code, ILanguage language)
    {
        var formatter = new HtmlFormatter();
        var html = formatter.GetHtmlString(code, language);

        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var preNode = doc.DocumentNode.SelectSingleNode("//pre");
        if (preNode is null)
            return [new ColorToken(code, "#000000")];

        var tokens = new List<ColorToken>();
        foreach (var node in preNode.ChildNodes)
        {
            if (node.NodeType == HtmlNodeType.Text)
            {
                tokens.Add(new ColorToken(WebUtility.HtmlDecode(node.InnerHtml), "#000000"));
            }
            else if (node.Name == "span")
            {
                var color = ExtractColor(node.GetAttributeValue("style", ""));
                tokens.Add(new ColorToken(WebUtility.HtmlDecode(node.InnerHtml), color));
            }
        }

        return tokens;
    }

    private static List<List<ColorToken>> SplitIntoLines(List<ColorToken> tokens)
    {
        var lines = new List<List<ColorToken>>();
        var current = new List<ColorToken>();
        lines.Add(current);

        foreach (var token in tokens)
        {
            var parts = token.Text.Split('\n');
            for (int i = 0; i < parts.Length; i++)
            {
                if (i > 0)
                {
                    current = [];
                    lines.Add(current);
                }
                if (parts[i].Length > 0)
                    current.Add(new ColorToken(parts[i], token.Color));
            }
        }

        return lines;
    }

    private static string ExtractColor(string style)
    {
        var idx = style.IndexOf("color:", StringComparison.OrdinalIgnoreCase);
        if (idx < 0) return "#000000";
        int start = idx + 6;
        int end = style.IndexOf(';', start);
        return end < 0 ? style[start..] : style[start..end];
    }

    private static PdfBrush CreateBrush(string hex)
    {
        if (hex == "#000000") return PdfBrushes.Black;
        hex = hex.TrimStart('#');
        if (hex.Length != 6) return PdfBrushes.Black;
        byte r = Convert.ToByte(hex[0..2], 16);
        byte g = Convert.ToByte(hex[2..4], 16);
        byte b = Convert.ToByte(hex[4..6], 16);
        return new PdfSolidBrush(new PdfColor(r, g, b));
    }

    private static (string Drawn, float Advance) ClipToWidth(string text, PdfFont font, float x, float maxX)
    {
        float available = maxX - x;
        if (available <= 0)
            return (string.Empty, 0f);

        var size = font.MeasureString(text);
        if (size.Width <= available)
            return (text, size.Width);

        // Binary-search the longest prefix that fits — handles non-Latin glyphs
        // whose width is not predictable from character count alone.
        int lo = 0, hi = text.Length;
        while (lo < hi)
        {
            int mid = (lo + hi + 1) / 2;
            var midSize = font.MeasureString(text[..mid]);
            if (midSize.Width <= available)
                lo = mid;
            else
                hi = mid - 1;
        }

        if (lo == 0)
            return (string.Empty, 0f);

        var clippedSize = font.MeasureString(text[..lo]);
        return (text[..lo], clippedSize.Width);
    }

    private static async Task<byte[]> ReadHeaderBytesAsync(string filePath, CancellationToken ct)
    {
        await using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        var buf = new byte[512];
        int read = await fs.ReadAsync(buf.AsMemory(0, 512), ct);
        return read < 512 ? buf[..read] : buf;
    }

    private readonly record struct ColorToken(string Text, string Color);
}
