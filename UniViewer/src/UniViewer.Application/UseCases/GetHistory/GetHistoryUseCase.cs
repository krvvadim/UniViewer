using UniViewer.Domain.Entities;
using UniViewer.Domain.Interfaces;

namespace UniViewer.Application.UseCases.GetHistory;

public sealed class GetHistoryUseCase(IHistoryRepository repository)
{
    public async Task<IReadOnlyList<HistoryEntry>> ExecuteAsync(
        GetHistoryQuery query,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var all = await repository.GetAllAsync(ct);

        IEnumerable<HistoryEntry> result = all;

        if (query.FolderFilter.HasValue)
            result = result.Where(e => e.ProjectFolderId == query.FolderFilter);

        if (query.FileTypeFilter.HasValue)
            result = result.Where(e => e.FileType == query.FileTypeFilter);

        if (query.CategoryFilter != FileTypeCategory.All)
        {
            var allowed = FileTypeCategoryMap.Resolve(query.CategoryFilter);
            result = result.Where(e => allowed.Contains(e.FileType));
        }

        if (!string.IsNullOrWhiteSpace(query.SearchText))
        {
            var term = query.SearchText.Trim();
            result = result.Where(e =>
                e.FileName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var now = DateTimeOffset.UtcNow;
        result = query.Filter switch
        {
            HistoryFilter.Today => result.Where(e => e.OpenedAt.Date == now.Date),
            HistoryFilter.Week  => result.Where(e => (now - e.OpenedAt).TotalDays <= 7),
            HistoryFilter.Month => result.Where(e => (now - e.OpenedAt).TotalDays <= 30),
            _                   => result,
        };

        return result.OrderByDescending(e => e.OpenedAt).ToList();
    }
}
