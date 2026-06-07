using UniViewer.Domain.ValueObjects;

namespace UniViewer.Application.DTOs;

public sealed record FileMetadataDto(
    string Name,
    string FullPath,
    FileType Type,
    long SizeBytes,
    DateTimeOffset LastModified);
