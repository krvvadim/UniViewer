using UniViewer.Domain.ValueObjects;

namespace UniViewer.Application.UseCases.BrowseArchive;

public sealed record BrowseArchiveRequest(FilePath ArchivePath);
