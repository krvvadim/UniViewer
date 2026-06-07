using FluentAssertions;
using UniViewer.Application.DTOs;
using UniViewer.Application.Services;

namespace UniViewer.Tests.Infrastructure;

public sealed class ArchiveTreeBuilderTests
{
    [Fact]
    public void BuildTree_FlatEntries_ProducesCorrectRoot()
    {
        var entries = new List<ArchiveEntryDto>
        {
            new("readme.md", "readme.md", false, 100, null),
            new("main.cs", "main.cs", false, 200, null),
        };

        var tree = ArchiveTreeBuilder.BuildTree(entries);

        tree.Name.Should().Be("/");
        tree.IsDirectory.Should().BeTrue();
        tree.Children.Should().HaveCount(2);
        tree.Children.Select(c => c.Name).Should().Contain("readme.md");
        tree.Children.Select(c => c.Name).Should().Contain("main.cs");
    }

    [Fact]
    public void BuildTree_NestedEntries_ProducesNestedTree()
    {
        var entries = new List<ArchiveEntryDto>
        {
            new("src", "src", true, 0, null),
            new("src/App.cs", "App.cs", false, 300, "src"),
            new("src/Utils", "Utils", true, 0, "src"),
            new("src/Utils/Helper.cs", "Helper.cs", false, 150, "src/Utils"),
        };

        var tree = ArchiveTreeBuilder.BuildTree(entries);

        var src = tree.Children.Single(c => c.Name == "src");
        src.IsDirectory.Should().BeTrue();
        src.Children.Should().HaveCount(2);

        var utils = src.Children.Single(c => c.Name == "Utils");
        utils.IsDirectory.Should().BeTrue();
        utils.Children.Single().Name.Should().Be("Helper.cs");
    }

    [Fact]
    public void BuildTree_EmptyEntries_ReturnsEmptyRoot()
    {
        var tree = ArchiveTreeBuilder.BuildTree([]);

        tree.Name.Should().Be("/");
        tree.Children.Should().BeEmpty();
    }

    [Fact]
    public void BuildTree_DirsBeforeFiles_OrdersCorrectly()
    {
        var entries = new List<ArchiveEntryDto>
        {
            new("b_file.txt", "b_file.txt", false, 10, null),
            new("a_dir", "a_dir", true, 0, null),
            new("a_dir/child.txt", "child.txt", false, 5, "a_dir"),
        };

        var tree = ArchiveTreeBuilder.BuildTree(entries);

        // Directories first, then files, alphabetically within each group
        tree.Children[0].IsDirectory.Should().BeTrue();
        tree.Children[1].IsDirectory.Should().BeFalse();
    }

    [Fact]
    public void BuildTree_NullEntries_ThrowsArgumentNullException()
    {
        var act = () => ArchiveTreeBuilder.BuildTree(null!);
        act.Should().Throw<ArgumentNullException>();
    }
}
