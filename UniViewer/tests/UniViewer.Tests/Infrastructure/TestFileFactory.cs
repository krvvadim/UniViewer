using System.IO.Compression;

namespace UniViewer.Tests.Infrastructure;

/// <summary>
/// Генерує мінімальні валідні тестові файли у тимчасових директоріях.
/// </summary>
internal static class TestFileFactory
{
    private static readonly string TempDir =
        Path.Combine(Path.GetTempPath(), $"uvtest_{Guid.NewGuid():N}");

    static TestFileFactory() => Directory.CreateDirectory(TempDir);

    public static string CreatePdf()
    {
        var path = Tmp("sample.pdf");
        // Мінімальний валідний PDF-заголовок
        File.WriteAllBytes(path, "%PDF-1.4\n%%EOF"u8.ToArray());
        return path;
    }

    public static string CreateJpeg()
    {
        var path = Tmp("photo.jpg");
        byte[] header = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46, 0x49, 0x46, 0x00, 0x01];
        File.WriteAllBytes(path, header);
        return path;
    }

    public static string CreatePng()
    {
        var path = Tmp("image.png");
        byte[] sig = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        File.WriteAllBytes(path, sig);
        return path;
    }

    public static string CreateZip(params (string name, string content)[] entries)
    {
        var path = Tmp($"archive_{Guid.NewGuid():N}.zip");
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
        foreach (var (name, content) in entries)
        {
            var entry = zip.CreateEntry(name);
            using var writer = new StreamWriter(entry.Open());
            writer.Write(content);
        }
        return path;
    }

    public static string CreateDocx()
    {
        // DOCX — це ZIP з word/document.xml всередині
        return CreateZipWithEntry("sample.docx", "word/document.xml", "<w:document/>");
    }

    public static string CreateXlsx()
        => CreateZipWithEntry("sample.xlsx", "xl/workbook.xml", "<workbook/>");

    public static string CreatePptx()
        => CreateZipWithEntry("sample.pptx", "ppt/presentation.xml", "<p:presentation/>");

    public static string CreatePlainText()
    {
        var path = Tmp("plain.txt");
        File.WriteAllText(path, "Hello UniViewer\nLine 2");
        return path;
    }

    public static string CreateJson()
    {
        var path = Tmp("data.json");
        File.WriteAllText(path, """{"name":"UniViewer","version":"1.0"}""");
        return path;
    }

    public static string CreateHtml()
    {
        var path = Tmp("page.html");
        File.WriteAllText(path, "<!DOCTYPE html><html><body><h1>Test</h1></body></html>");
        return path;
    }

    public static string CreateSourceCode()
    {
        var path = Tmp("script.cs");
        File.WriteAllText(path, "namespace Test; class Program { static void Main() {} }");
        return path;
    }

    public static string CreateRenamedDocxAsZip()
    {
        // DOCX перейменований у .zip — детектор має розпізнати за вмістом
        var realDocxPath = CreateZipWithEntry("renamed_internal.docx", "word/document.xml", "<w:document/>");
        var renamedPath = Tmp("renamed.docx.zip");
        File.Copy(realDocxPath, renamedPath, overwrite: true);
        return renamedPath;
    }

    public static void Cleanup()
    {
        if (Directory.Exists(TempDir))
            Directory.Delete(TempDir, recursive: true);
    }

    private static string Tmp(string name) => Path.Combine(TempDir, name);

    private static string CreateZipWithEntry(string zipName, string entryName, string entryContent)
    {
        var path = Tmp(zipName);
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
        var entry = zip.CreateEntry(entryName);
        using var writer = new StreamWriter(entry.Open());
        writer.Write(entryContent);
        return path;
    }
}
