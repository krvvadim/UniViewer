using FluentAssertions;
using UniViewer.Domain.Entities;
using UniViewer.Domain.ValueObjects;
using UniViewer.Infrastructure.Persistence;

namespace UniViewer.Tests.Infrastructure;

public sealed class HistoryRepositoryTests : DbTestBase
{
    private HistoryRepository CreateRepository() => new(DbContext);

    private static HistoryEntry MakeEntry(string fileName = "test.pdf") => new()
    {
        Id = Guid.NewGuid(),
        FilePath = $"/cache/{fileName}",
        FileName = fileName,
        FileType = FileType.Pdf,
        FileSize = 1024,
        OpenedAt = DateTimeOffset.UtcNow,
    };

    [Fact]
    public async Task AddAsync_ShouldPersistEntry()
    {
        var repo = CreateRepository();
        var entry = MakeEntry();

        await repo.AddAsync(entry);

        var all = await repo.GetAllAsync();
        all.Should().ContainSingle(e => e.Id == entry.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotExists_ReturnsNull()
    {
        var repo = CreateRepository();

        var result = await repo.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllInsertedEntries()
    {
        var repo = CreateRepository();
        var a = MakeEntry("a.pdf");
        var b = MakeEntry("b.docx");
        await repo.AddAsync(a);
        await repo.AddAsync(b);

        var all = await repo.GetAllAsync();

        all.Should().HaveCount(2);
        all.Select(e => e.Id).Should().Contain([a.Id, b.Id]);
    }

    [Fact]
    public async Task UpdateAsync_ChangesAreReflected()
    {
        var repo = CreateRepository();
        var entry = MakeEntry();
        await repo.AddAsync(entry);

        entry.IsFavorite = true;
        entry.LastViewedPage = 5;
        await repo.UpdateAsync(entry);

        var updated = await repo.GetByIdAsync(entry.Id);
        updated!.IsFavorite.Should().BeTrue();
        updated.LastViewedPage.Should().Be(5);
    }

    [Fact]
    public async Task DeleteAsync_RemovesEntry()
    {
        var repo = CreateRepository();
        var entry = MakeEntry();
        await repo.AddAsync(entry);

        await repo.DeleteAsync(entry.Id);

        var result = await repo.GetByIdAsync(entry.Id);
        result.Should().BeNull();
    }

    [Fact]
    public async Task ClearAllAsync_RemovesAll()
    {
        var repo = CreateRepository();
        await repo.AddAsync(MakeEntry("a.pdf"));
        await repo.AddAsync(MakeEntry("b.pdf"));

        await repo.ClearAllAsync();

        var all = await repo.GetAllAsync();
        all.Should().BeEmpty();
    }

    [Fact]
    public async Task GetByFolderAsync_ReturnsOnlyMatchingEntries()
    {
        var repo = CreateRepository();
        var folderId = Guid.NewGuid();
        var inFolder = MakeEntry("in.pdf");
        inFolder.ProjectFolderId = folderId;
        var outFolder = MakeEntry("out.pdf");

        await repo.AddAsync(inFolder);
        await repo.AddAsync(outFolder);

        var result = await repo.GetByFolderAsync(folderId);
        result.Should().ContainSingle(e => e.Id == inFolder.Id);
    }
}
