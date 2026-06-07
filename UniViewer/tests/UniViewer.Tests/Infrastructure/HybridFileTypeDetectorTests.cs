using FluentAssertions;
using UniViewer.Domain.ValueObjects;
using UniViewer.Infrastructure.FileTypeDetection;

namespace UniViewer.Tests.Infrastructure;

public sealed class HybridFileTypeDetectorTests
{
    private static HybridFileTypeDetector CreateDetector() => new();

    [Fact]
    public async Task DetectAsync_Pdf_ReturnsPdf()
    {
        var path = FilePath.Create(TestFileFactory.CreatePdf());
        var result = await CreateDetector().DetectAsync(path);
        result.Should().Be(FileType.Pdf);
    }

    [Fact]
    public async Task DetectAsync_Jpeg_ReturnsJpegImage()
    {
        var path = FilePath.Create(TestFileFactory.CreateJpeg());
        var result = await CreateDetector().DetectAsync(path);
        result.Should().Be(FileType.JpegImage);
    }

    [Fact]
    public async Task DetectAsync_Png_ReturnsPngImage()
    {
        var path = FilePath.Create(TestFileFactory.CreatePng());
        var result = await CreateDetector().DetectAsync(path);
        result.Should().Be(FileType.PngImage);
    }

    [Fact]
    public async Task DetectAsync_Docx_ReturnsDocx()
    {
        var path = FilePath.Create(TestFileFactory.CreateDocx());
        var result = await CreateDetector().DetectAsync(path);
        result.Should().Be(FileType.Docx);
    }

    [Fact]
    public async Task DetectAsync_Xlsx_ReturnsXlsx()
    {
        var path = FilePath.Create(TestFileFactory.CreateXlsx());
        var result = await CreateDetector().DetectAsync(path);
        result.Should().Be(FileType.Xlsx);
    }

    [Fact]
    public async Task DetectAsync_Pptx_ReturnsPptx()
    {
        var path = FilePath.Create(TestFileFactory.CreatePptx());
        var result = await CreateDetector().DetectAsync(path);
        result.Should().Be(FileType.Pptx);
    }

    [Fact]
    public async Task DetectAsync_Zip_ReturnsZipArchive()
    {
        var path = FilePath.Create(TestFileFactory.CreateZip(("readme.txt", "hello")));
        var result = await CreateDetector().DetectAsync(path);
        result.Should().Be(FileType.ZipArchive);
    }

    [Fact]
    public async Task DetectAsync_PlainText_ReturnsPlainText()
    {
        var path = FilePath.Create(TestFileFactory.CreatePlainText());
        var result = await CreateDetector().DetectAsync(path);
        result.Should().Be(FileType.PlainText);
    }

    [Fact]
    public async Task DetectAsync_Json_ReturnsJson()
    {
        var path = FilePath.Create(TestFileFactory.CreateJson());
        var result = await CreateDetector().DetectAsync(path);
        result.Should().Be(FileType.Json);
    }

    [Fact]
    public async Task DetectAsync_Html_ReturnsHtml()
    {
        var path = FilePath.Create(TestFileFactory.CreateHtml());
        var result = await CreateDetector().DetectAsync(path);
        result.Should().Be(FileType.Html);
    }

    [Fact]
    public async Task DetectAsync_CsSourceCode_ReturnsSourceCode()
    {
        var path = FilePath.Create(TestFileFactory.CreateSourceCode());
        var result = await CreateDetector().DetectAsync(path);
        result.Should().Be(FileType.SourceCode);
    }

    [Fact]
    public async Task DetectAsync_DocxRenamedAsZip_ReturnsDocx()
    {
        // Файл з розширенням .zip але вмістом DOCX — гібрид має розпізнати як Docx
        var path = FilePath.Create(TestFileFactory.CreateRenamedDocxAsZip());
        var result = await CreateDetector().DetectAsync(path);
        result.Should().Be(FileType.Docx);
    }

    [Fact]
    public async Task DetectAsync_NonExistentFile_ReturnsUnknown()
    {
        var path = FilePath.Create(Path.Combine(Path.GetTempPath(), "nonexistent_xyz.pdf"));
        var result = await CreateDetector().DetectAsync(path);
        result.Should().Be(FileType.Unknown);
    }
}
