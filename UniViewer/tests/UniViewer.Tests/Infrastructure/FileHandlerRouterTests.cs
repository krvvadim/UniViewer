using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using UniViewer.Application.Services;
using UniViewer.Domain.Exceptions;
using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;
using UniViewer.Infrastructure;
using UniViewer.Infrastructure.FileHandlers;

namespace UniViewer.Tests.Infrastructure;

public sealed class FileHandlerRouterTests : IAsyncLifetime
{
    private IServiceProvider _provider = null!;
    private string _dbPath = "";

    public async Task InitializeAsync()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"routertest_{Guid.NewGuid():N}.db");
        var services = new ServiceCollection();
        services.AddInfrastructure(_dbPath);
        // The Presentation layer normally supplies IEmbeddedFontProvider; tests
        // only need the router to wire up successfully, so we register a stub
        // that returns no font bytes.
        services.AddSingleton<IEmbeddedFontProvider>(new StubEmbeddedFontProvider());
        _provider = services.BuildServiceProvider();

        var db = _provider.GetRequiredService<UniViewer.Infrastructure.Persistence.UniViewerDbContext>();
        await db.InitializeAsync();
    }

    private sealed class StubEmbeddedFontProvider : IEmbeddedFontProvider
    {
        public Task<byte[]> GetMonospaceFontBytesAsync(CancellationToken ct = default)
            => Task.FromResult(Array.Empty<byte>());
    }

    public async Task DisposeAsync()
    {
        if (_provider is IAsyncDisposable ad)
            await ad.DisposeAsync();
        if (File.Exists(_dbPath))
            File.Delete(_dbPath);
    }

    [Theory]
    [InlineData(FileType.Pdf, typeof(PdfPassthroughHandler))]
    [InlineData(FileType.Docx, typeof(DocxHandler))]
    [InlineData(FileType.LegacyDoc, typeof(DocxHandler))]
    [InlineData(FileType.Rtf, typeof(RtfHandler))]
    [InlineData(FileType.Xlsx, typeof(XlsxHandler))]
    [InlineData(FileType.LegacyXls, typeof(XlsxHandler))]
    [InlineData(FileType.Csv, typeof(CsvHandler))]
    [InlineData(FileType.Pptx, typeof(PptxHandler))]
    [InlineData(FileType.JpegImage, typeof(ImageHandler))]
    [InlineData(FileType.PngImage, typeof(ImageHandler))]
    [InlineData(FileType.BmpImage, typeof(ImageHandler))]
    [InlineData(FileType.GifImage, typeof(ImageHandler))]
    [InlineData(FileType.TrueTypeFont, typeof(TrueTypeFontHandler))]
    [InlineData(FileType.Djvu, typeof(DjvuHandler))]
    [InlineData(FileType.PlainText, typeof(PlainTextHandler))]
    [InlineData(FileType.Json, typeof(SourceCodeHandler))]
    [InlineData(FileType.Xml, typeof(SourceCodeHandler))]
    // HTML defaults to source-code rendering; the explicit HTML page renderer
    // is reached via IFileHandlerRouter.GetHtmlPageHandler().
    [InlineData(FileType.Html, typeof(SourceCodeHandler))]
    [InlineData(FileType.Css, typeof(SourceCodeHandler))]
    [InlineData(FileType.SourceCode, typeof(SourceCodeHandler))]
    [InlineData(FileType.ZipArchive, typeof(ZipArchiveHandler))]
    [InlineData(FileType.RarArchive, typeof(RarArchiveHandler))]
    public void GetHandler_ReturnsCorrectHandlerType(FileType fileType, Type expectedHandlerType)
    {
        using var scope = _provider.CreateScope();
        var router = scope.ServiceProvider.GetRequiredService<IFileHandlerRouter>();

        var handler = router.GetHandler(fileType);

        handler.Should().BeOfType(expectedHandlerType);
    }

    [Theory]
    [InlineData(FileType.Unknown)]
    public void GetHandler_ThrowsForUnsupportedType(FileType fileType)
    {
        using var scope = _provider.CreateScope();
        var router = scope.ServiceProvider.GetRequiredService<IFileHandlerRouter>();

        var act = () => router.GetHandler(fileType);

        act.Should().Throw<UnsupportedFileTypeException>();
    }

    [Fact]
    public void GetHtmlPageHandler_ReturnsHtmlHandler()
    {
        using var scope = _provider.CreateScope();
        var router = scope.ServiceProvider.GetRequiredService<IFileHandlerRouter>();

        var handler = router.GetHtmlPageHandler();

        handler.Should().BeOfType<HtmlHandler>();
    }

    [Fact]
    public void GetHandler_AllKnownTypesExceptUnknown_AreHandled()
    {
        using var scope = _provider.CreateScope();
        var router = scope.ServiceProvider.GetRequiredService<IFileHandlerRouter>();

        foreach (FileType fileType in Enum.GetValues<FileType>())
        {
            if (fileType is FileType.Unknown) continue;

            var act = () => router.GetHandler(fileType);
            act.Should().NotThrow($"FileType.{fileType} must have a registered handler");
        }
    }
}
