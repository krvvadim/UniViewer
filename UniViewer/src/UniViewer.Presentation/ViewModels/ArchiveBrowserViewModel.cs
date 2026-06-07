using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UniViewer.Application.DTOs;
using UniViewer.Application.Services;
using UniViewer.Application.UseCases.BrowseArchive;
using UniViewer.Application.UseCases.OpenArchiveEntry;
using UniViewer.Domain.Exceptions;
using UniViewer.Domain.ValueObjects;
using UniViewer.Presentation.Resources.Strings;

namespace UniViewer.Presentation.ViewModels;

/// <summary>
/// Drives the archive browser page. Holds the full hierarchical tree built by
/// <see cref="ArchiveTreeBuilder"/> and projects it onto a flat
/// <see cref="VisibleRows"/> list with per-folder expand state. The flat-list
/// representation lets a single virtualised CollectionView render arbitrarily
/// deep trees without recursive DataTemplates.
/// </summary>
[QueryProperty(nameof(ArchivePath), "ArchivePath")]
public sealed partial class ArchiveBrowserViewModel : ObservableObject
{
    private readonly BrowseArchiveUseCase _browseUseCase;
    private readonly OpenArchiveEntryUseCase _openEntryUseCase;

    private ArchiveTreeNode? _rootNode;
    private readonly HashSet<string> _expandedPaths = new(StringComparer.OrdinalIgnoreCase);

    [ObservableProperty]
    private string? _archivePath;

    [ObservableProperty]
    private IReadOnlyList<ArchiveTreeRow> _visibleRows = [];

    [ObservableProperty]
    private string _archiveTitle = "";

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    public ArchiveBrowserViewModel(
        BrowseArchiveUseCase browseUseCase,
        OpenArchiveEntryUseCase openEntryUseCase)
    {
        _browseUseCase = browseUseCase;
        _openEntryUseCase = openEntryUseCase;
    }

    partial void OnArchivePathChanged(string? value)
    {
        if (!string.IsNullOrEmpty(value))
            _ = LoadAsync(value);
    }

    private async Task LoadAsync(string path)
    {
        IsBusy = true;
        ErrorMessage = null;
        _expandedPaths.Clear();
        try
        {
            var filePath = FilePath.Create(path);
            ArchiveTitle = Path.GetFileName(path);
            var entries = await _browseUseCase.ExecuteAsync(new BrowseArchiveRequest(filePath));
            _rootNode = ArchiveTreeBuilder.BuildTree(entries);
            RebuildVisibleRows();
        }
        catch (OperationCanceledException) { }
        catch (CorruptedArchiveException)
        {
            ErrorMessage = AppResources.FileCorrupted;
        }
        catch (ArgumentException)
        {
            ErrorMessage = AppResources.UnexpectedError;
        }
        catch (IOException)
        {
            ErrorMessage = AppResources.UnexpectedError;
        }
        catch (InvalidOperationException)
        {
            ErrorMessage = AppResources.UnexpectedError;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SelectRowAsync(ArchiveTreeRow row, CancellationToken ct)
    {
        if (row is null) return;

        if (row.IsDirectory)
        {
            ToggleExpanded(row);
            return;
        }

        if (string.IsNullOrEmpty(ArchivePath)) return;

        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var archivePath = FilePath.Create(ArchivePath);
            var result = await _openEntryUseCase.ExecuteAsync(
                new OpenArchiveEntryRequest(archivePath, row.Node.FullPath), ct);

            switch (result.RenderResult.Type)
            {
                case RenderType.Pdf:
                    await Shell.Current.GoToAsync("PdfViewer", new Dictionary<string, object>
                    {
                        { "PdfPath", result.RenderResult.PdfPath! },
                        { "Title", Path.GetFileNameWithoutExtension(row.Node.FullPath) },
                        { "SourceFilePath", result.RenderResult.SourceFile.Value },
                        { "IsHtmlFile", result.FileType == FileType.Html },
                    });
                    break;
                case RenderType.WebView:
                    await Shell.Current.GoToAsync("DjvuViewer", new Dictionary<string, object>
                    {
                        { "SourceFilePath", result.RenderResult.SourceFile.Value },
                        { "Title", Path.GetFileNameWithoutExtension(row.Node.FullPath) },
                    });
                    break;
                default:
                    await Shell.Current.GoToAsync("ArchiveBrowser", new Dictionary<string, object>
                    {
                        { "ArchivePath", result.RenderResult.SourceFile.Value },
                    });
                    break;
            }
        }
        catch (OperationCanceledException) { }
        catch (UnsupportedFileTypeException)
        {
            ErrorMessage = AppResources.UnsupportedFileType;
        }
        catch (FileConversionException)
        {
            ErrorMessage = AppResources.FileCorrupted;
        }
        catch (CorruptedArchiveException)
        {
            ErrorMessage = AppResources.FileCorrupted;
        }
        catch (InvalidOperationException)
        {
            ErrorMessage = AppResources.UnexpectedError;
        }
        catch (IOException)
        {
            ErrorMessage = AppResources.UnexpectedError;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void ExpandAll()
    {
        if (_rootNode is null) return;
        CollectFolderPaths(_rootNode, _expandedPaths);
        RebuildVisibleRows();
    }

    [RelayCommand]
    private void CollapseAll()
    {
        _expandedPaths.Clear();
        RebuildVisibleRows();
    }

    [RelayCommand]
    private static async Task CloseAsync()
        => await Shell.Current.GoToAsync("..");

    private void ToggleExpanded(ArchiveTreeRow row)
    {
        if (!row.HasChildren) return;

        if (_expandedPaths.Contains(row.Node.FullPath))
            _expandedPaths.Remove(row.Node.FullPath);
        else
            _expandedPaths.Add(row.Node.FullPath);

        RebuildVisibleRows();
    }

    private void RebuildVisibleRows()
    {
        if (_rootNode is null)
        {
            VisibleRows = [];
            return;
        }

        var rows = new List<ArchiveTreeRow>();
        // The synthetic root represents the archive itself; render its children
        // as the top level of the tree so users see the actual entries first.
        foreach (var child in OrderChildren(_rootNode.Children))
            AppendRow(rows, child, depth: 0);

        VisibleRows = rows;
    }

    private void AppendRow(List<ArchiveTreeRow> sink, ArchiveTreeNode node, int depth)
    {
        var isExpanded = _expandedPaths.Contains(node.FullPath);
        var row = new ArchiveTreeRow(node, depth) { IsExpanded = isExpanded };
        sink.Add(row);

        if (node.IsDirectory && isExpanded)
        {
            foreach (var child in OrderChildren(node.Children))
                AppendRow(sink, child, depth + 1);
        }
    }

    private static IEnumerable<ArchiveTreeNode> OrderChildren(IReadOnlyList<ArchiveTreeNode> children)
        => children
            .OrderBy(n => n.IsDirectory ? 0 : 1)
            .ThenBy(n => n.Name, StringComparer.OrdinalIgnoreCase);

    private static void CollectFolderPaths(ArchiveTreeNode node, HashSet<string> sink)
    {
        if (node.IsDirectory)
            sink.Add(node.FullPath);

        foreach (var child in node.Children)
            CollectFolderPaths(child, sink);
    }
}
