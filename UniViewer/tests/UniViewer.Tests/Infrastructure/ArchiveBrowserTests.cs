using FluentAssertions;
using UniViewer.Application.DTOs;
using UniViewer.Domain.Exceptions;
using UniViewer.Domain.ValueObjects;
using UniViewer.Infrastructure.Archives;

namespace UniViewer.Tests.Infrastructure;

public sealed class ArchiveBrowserTests
{
    private readonly SharpCompressArchiveBrowser _browser = new();

    [Fact]
    public async Task BrowseAsync_FlatZip_ReturnsAllEntries()
    {
        var zipPath = TestFileFactory.CreateZip(
            ("readme.md", "# Hello"),
            ("main.cs", "class A {}"));
        var path = FilePath.Create(zipPath);

        var entries = await _browser.BrowseAsync(path);

        entries.Should().HaveCount(2);
        entries.Should().Contain(e => e.Name == "readme.md" && !e.IsDirectory);
        entries.Should().Contain(e => e.Name == "main.cs" && !e.IsDirectory);
    }

    [Fact]
    public async Task BrowseAsync_NestedZip_SynthesizesIntermediateDirs()
    {
        var zipPath = TestFileFactory.CreateZip(
            ("src/App.cs", "class App {}"),
            ("src/Utils/Helper.cs", "class Helper {}"));
        var path = FilePath.Create(zipPath);

        var entries = await _browser.BrowseAsync(path);

        entries.Should().Contain(e => e.Path == "src" && e.IsDirectory);
        entries.Should().Contain(e => e.Path == "src/Utils" && e.IsDirectory);
        entries.Should().Contain(e => e.Name == "App.cs" && !e.IsDirectory);
        entries.Should().Contain(e => e.Name == "Helper.cs" && !e.IsDirectory);
    }

    [Fact]
    public async Task BrowseAsync_Entry_HasCorrectParentPath()
    {
        var zipPath = TestFileFactory.CreateZip(("folder/file.txt", "content"));
        var path = FilePath.Create(zipPath);

        var entries = await _browser.BrowseAsync(path);

        var file = entries.Single(e => e.Name == "file.txt");
        file.ParentPath.Should().Be("folder");
        file.Path.Should().Be("folder/file.txt");
    }

    [Fact]
    public async Task BrowseAsync_RootLevelEntries_HaveNullParentPath()
    {
        var zipPath = TestFileFactory.CreateZip(("root.txt", "hello"));
        var path = FilePath.Create(zipPath);

        var entries = await _browser.BrowseAsync(path);

        var file = entries.Single(e => e.Name == "root.txt");
        file.ParentPath.Should().BeNull();
    }

    [Fact]
    public async Task BrowseAsync_NonExistentFile_ThrowsCorruptedArchiveException()
    {
        var path = FilePath.Create(Path.Combine(Path.GetTempPath(), "nonexistent.zip"));

        var act = async () => await _browser.BrowseAsync(path);

        await act.Should().ThrowAsync<CorruptedArchiveException>();
    }

    [Fact]
    public async Task BrowseAsync_ZipWithDocx_ReturnsDocxEntry()
    {
        var zipPath = TestFileFactory.CreateZip(("document.docx", "PK\x03\x04"));
        var path = FilePath.Create(zipPath);

        var entries = await _browser.BrowseAsync(path);

        entries.Should().Contain(e => e.Name == "document.docx");
    }
}
