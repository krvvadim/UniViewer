using FluentAssertions;
using UniViewer.Domain.Entities;
using UniViewer.Infrastructure.Persistence;

namespace UniViewer.Tests.Infrastructure;

public sealed class ProjectFolderRepositoryTests : DbTestBase
{
    private ProjectFolderRepository CreateRepository() => new(DbContext);

    private static ProjectFolder MakeFolder(string name = "Проект") => new()
    {
        Id = Guid.NewGuid(),
        Name = name,
        CreatedAt = DateTimeOffset.UtcNow,
        ColorHex = "#0066CC",
    };

    [Fact]
    public async Task AddAsync_ShouldPersistFolder()
    {
        var repo = CreateRepository();
        var folder = MakeFolder();

        await repo.AddAsync(folder);

        var all = await repo.GetAllAsync();
        all.Should().ContainSingle(f => f.Id == folder.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotExists_ReturnsNull()
    {
        var repo = CreateRepository();

        var result = await repo.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllFolders()
    {
        var repo = CreateRepository();
        await repo.AddAsync(MakeFolder("Alpha"));
        await repo.AddAsync(MakeFolder("Beta"));

        var all = await repo.GetAllAsync();

        all.Should().HaveCount(2);
    }

    [Fact]
    public async Task UpdateAsync_NameAndColorChanged()
    {
        var repo = CreateRepository();
        var folder = MakeFolder("Old");
        await repo.AddAsync(folder);

        folder.Name = "New";
        folder.ColorHex = "#FF0000";
        await repo.UpdateAsync(folder);

        var updated = await repo.GetByIdAsync(folder.Id);
        updated!.Name.Should().Be("New");
        updated.ColorHex.Should().Be("#FF0000");
    }

    [Fact]
    public async Task DeleteAsync_RemovesFolder()
    {
        var repo = CreateRepository();
        var folder = MakeFolder();
        await repo.AddAsync(folder);

        await repo.DeleteAsync(folder.Id);

        var result = await repo.GetByIdAsync(folder.Id);
        result.Should().BeNull();
    }
}
