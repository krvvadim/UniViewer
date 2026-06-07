namespace UniViewer.Application.DTOs;

public sealed record ArchiveEntryDto(
    string Path,
    string Name,
    bool IsDirectory,
    long SizeBytes,
    string? ParentPath);
