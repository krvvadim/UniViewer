using UniViewer.Domain.ValueObjects;

namespace UniViewer.Application.UseCases.GetHistory;

public enum HistoryFilter { AllTime, Today, Week, Month }

/// <summary>
/// Coarse-grained file-type buckets used by the history filter UI so users
/// don't have to scroll through every individual <see cref="FileType"/>.
/// </summary>
public enum FileTypeCategory
{
    All,
    Documents,
    Spreadsheets,
    Presentations,
    TextAndCode,
    Images,
    Fonts,
    Archives,
}

public sealed record GetHistoryQuery(
    HistoryFilter Filter = HistoryFilter.AllTime,
    FileType? FileTypeFilter = null,
    FileTypeCategory CategoryFilter = FileTypeCategory.All,
    Guid? FolderFilter = null,
    string? SearchText = null);
