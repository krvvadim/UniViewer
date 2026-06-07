using UniViewer.Domain.ValueObjects;

namespace UniViewer.Application.UseCases.OpenArchiveEntry;

public sealed record OpenArchiveEntryRequest(FilePath ArchivePath, string EntryPath);
