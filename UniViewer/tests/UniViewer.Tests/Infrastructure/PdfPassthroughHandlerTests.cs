using FluentAssertions;
using UniViewer.Domain.ValueObjects;
using UniViewer.Infrastructure.FileHandlers;

namespace UniViewer.Tests.Infrastructure;

public sealed class PdfPassthroughHandlerTests
{
    private readonly PdfPassthroughHandler _handler = new();

    [Fact]
    public void SupportedTypes_ContainsPdf()
    {
        _handler.SupportedTypes.Should().Contain(FileType.Pdf);
        _handler.SupportedTypes.Should().HaveCount(1);
    }

    [Fact]
    public async Task HandleAsync_ReturnsPdfRenderResult()
    {
        var path = TestFileFactory.CreatePdf();
        var filePath = FilePath.Create(path);

        var result = await _handler.HandleAsync(filePath);

        result.Type.Should().Be(RenderType.Pdf);
        result.PdfPath.Should().Be(path);
        result.SourceFile.Value.Should().Be(path);
    }

    [Fact]
    public async Task HandleAsync_DoesNotCopyOrModifyFile()
    {
        var path = TestFileFactory.CreatePdf();
        var originalBytes = await File.ReadAllBytesAsync(path);
        var filePath = FilePath.Create(path);

        await _handler.HandleAsync(filePath);

        var afterBytes = await File.ReadAllBytesAsync(path);
        afterBytes.Should().Equal(originalBytes);
    }
}
