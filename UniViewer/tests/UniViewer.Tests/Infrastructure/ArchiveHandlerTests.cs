using FluentAssertions;
using UniViewer.Domain.ValueObjects;
using UniViewer.Infrastructure.FileHandlers;

namespace UniViewer.Tests.Infrastructure;

public sealed class ArchiveHandlerTests
{
    [Fact]
    public async Task ZipArchiveHandler_HandleAsync_ReturnsArchiveTree()
    {
        var handler = new ZipArchiveHandler();
        var zipPath = TestFileFactory.CreateZip(("test.txt", "hello"));
        var path = FilePath.Create(zipPath);

        var result = await handler.HandleAsync(path);

        result.Type.Should().Be(RenderType.ArchiveTree);
        result.SourceFile.Value.Should().Be(zipPath);
        result.PdfPath.Should().BeNull();
    }

    [Fact]
    public async Task RarArchiveHandler_HandleAsync_ReturnsArchiveTree()
    {
        var handler = new RarArchiveHandler();
        // RAR-обробник приймає будь-який шлях — архів не відкривається на цьому рівні
        var zipPath = TestFileFactory.CreateZip(("test.txt", "hello"));
        var path = FilePath.Create(zipPath);

        var result = await handler.HandleAsync(path);

        result.Type.Should().Be(RenderType.ArchiveTree);
        result.SourceFile.Value.Should().Be(zipPath);
        result.PdfPath.Should().BeNull();
    }

    [Fact]
    public void ZipArchiveHandler_SupportedTypes_ContainsZipArchive()
    {
        var handler = new ZipArchiveHandler();
        handler.SupportedTypes.Should().Contain(FileType.ZipArchive);
    }

    [Fact]
    public void RarArchiveHandler_SupportedTypes_ContainsRarArchive()
    {
        var handler = new RarArchiveHandler();
        handler.SupportedTypes.Should().Contain(FileType.RarArchive);
    }
}
