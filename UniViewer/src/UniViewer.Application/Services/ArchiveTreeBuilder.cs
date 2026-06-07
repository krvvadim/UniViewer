using UniViewer.Application.DTOs;

namespace UniViewer.Application.Services;

public sealed class ArchiveTreeBuilder
{
    public static ArchiveTreeNode BuildTree(IReadOnlyList<ArchiveEntryDto> flatEntries)
    {
        ArgumentNullException.ThrowIfNull(flatEntries);

        var nodeMap = new Dictionary<string, List<ArchiveEntryDto>>(StringComparer.OrdinalIgnoreCase);

        foreach (var entry in flatEntries)
        {
            var parent = entry.ParentPath ?? "";
            if (!nodeMap.TryGetValue(parent, out var siblings))
            {
                siblings = [];
                nodeMap[parent] = siblings;
            }
            siblings.Add(entry);
        }

        return BuildNode("", "/", true, sizeBytes: 0, nodeMap);
    }

    private static ArchiveTreeNode BuildNode(
        string fullPath,
        string name,
        bool isDirectory,
        long sizeBytes,
        Dictionary<string, List<ArchiveEntryDto>> nodeMap)
    {
        var children = new List<ArchiveTreeNode>();

        if (nodeMap.TryGetValue(fullPath, out var entries))
        {
            foreach (var entry in entries.OrderBy(e => !e.IsDirectory).ThenBy(e => e.Name))
            {
                children.Add(BuildNode(entry.Path, entry.Name, entry.IsDirectory, entry.SizeBytes, nodeMap));
            }
        }

        return new ArchiveTreeNode(name, fullPath, isDirectory, sizeBytes, children);
    }
}
