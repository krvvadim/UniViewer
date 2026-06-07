namespace UniViewer.Application.Services;

/// <summary>
/// Supplies bytes of a Unicode-capable monospace font that handlers embed into
/// generated PDFs. Standard Type1 PDF fonts (Courier/Helvetica) only cover
/// WinAnsi, so anything beyond Latin-1 — Cyrillic comments in source code,
/// non-ASCII file names, the Cyrillic pangram on a font specimen — crashes
/// Syncfusion's DrawString. An embedded TrueType font side-steps that limit.
/// </summary>
public interface IEmbeddedFontProvider
{
    Task<byte[]> GetMonospaceFontBytesAsync(CancellationToken ct = default);
}
