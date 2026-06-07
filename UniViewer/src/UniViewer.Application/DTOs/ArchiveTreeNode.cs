namespace UniViewer.Application.DTOs;

public sealed record ArchiveTreeNode(
    string Name,
    string FullPath,
    bool IsDirectory,
    long SizeBytes,
    IReadOnlyList<ArchiveTreeNode> Children);
