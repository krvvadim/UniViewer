using SharpCompress.Archives;
using UniViewer.Application.DTOs;
using UniViewer.Application.Services;
using UniViewer.Domain.Exceptions;
using UniViewer.Domain.ValueObjects;

namespace UniViewer.Infrastructure.Archives;

public sealed class SharpCompressArchiveBrowser : IArchiveBrowser
{
    public async Task<IReadOnlyList<ArchiveEntryDto>> BrowseAsync(FilePath path, CancellationToken ct = default)
    {
        try
        {
            // SharpCompress has no async API; offload to the thread pool to keep
            // the UI thread responsive on a large central directory.
            return await Task.Run(() => Browse(path.Value), ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new CorruptedArchiveException(path.Value, ex);
        }
    }

    private static List<ArchiveEntryDto> Browse(string filePath)
    {
        using var archive = ArchiveFactory.Open(filePath);
        var result = new List<ArchiveEntryDto>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var entry in archive.Entries)
        {
            var rawKey = entry.Key ?? "";
            var normalized = rawKey.TrimEnd('/');
            if (string.IsNullOrEmpty(normalized)) continue;

            bool isDirectory = entry.IsDirectory || rawKey.EndsWith('/');
            var parent = GetParentPath(normalized);
            var name = GetEntryName(normalized);

            if (seen.Add(normalized))
            {
                result.Add(new ArchiveEntryDto(
                    Path: normalized,
                    Name: name,
                    IsDirectory: isDirectory,
                    SizeBytes: entry.Size,
                    ParentPath: string.IsNullOrEmpty(parent) ? null : parent));
            }

            // Synthesize implicit intermediate directories
            SynthesizeDirs(parent, result, seen);
        }

        return result;
    }

    private static void SynthesizeDirs(string path, List<ArchiveEntryDto> result, HashSet<string> seen)
    {
        if (string.IsNullOrEmpty(path) || !seen.Add(path)) return;

        var parent = GetParentPath(path);
        result.Add(new ArchiveEntryDto(
            Path: path,
            Name: GetEntryName(path),
            IsDirectory: true,
            SizeBytes: 0,
            ParentPath: string.IsNullOrEmpty(parent) ? null : parent));

        SynthesizeDirs(parent, result, seen);
    }

    private static string GetParentPath(string path)
    {
        int slash = path.LastIndexOf('/');
        return slash < 0 ? "" : path[..slash];
    }

    private static string GetEntryName(string path)
    {
        int slash = path.LastIndexOf('/');
        return slash < 0 ? path : path[(slash + 1)..];
    }
}
