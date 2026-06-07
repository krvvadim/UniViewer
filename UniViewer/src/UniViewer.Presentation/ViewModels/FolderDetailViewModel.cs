using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UniViewer.Application.UseCases.GetHistory;
using UniViewer.Application.UseCases.ManageProjectFolders;
using UniViewer.Application.UseCases.OpenFile;
using UniViewer.Domain.Entities;
using UniViewer.Domain.Exceptions;
using UniViewer.Domain.ValueObjects;
using UniViewer.Presentation.Resources.Strings;
using OpenFileRequest = UniViewer.Application.UseCases.OpenFile.OpenFileRequest;

namespace UniViewer.Presentation.ViewModels;

[QueryProperty(nameof(FolderId), "FolderId")]
[QueryProperty(nameof(FolderName), "FolderName")]
public sealed partial class FolderDetailViewModel : ObservableObject
{
    private readonly GetHistoryUseCase _getHistoryUseCase;
    private readonly OpenFileUseCase _openFileUseCase;
    private readonly AssignFileToFolderUseCase _assignFileUseCase;
    private readonly RenameFolderUseCase _renameFolderUseCase;
    private readonly DeleteFolderUseCase _deleteFolderUseCase;

    [ObservableProperty]
    private string? _folderId;

    [ObservableProperty]
    private string _folderName = "";

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private bool _isOpeningFile;

    [ObservableProperty]
    private string? _busyFileName;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private IReadOnlyList<HistoryEntry> _files = [];

    public FolderDetailViewModel(
        GetHistoryUseCase getHistoryUseCase,
        OpenFileUseCase openFileUseCase,
        AssignFileToFolderUseCase assignFileUseCase,
        RenameFolderUseCase renameFolderUseCase,
        DeleteFolderUseCase deleteFolderUseCase)
    {
        _getHistoryUseCase = getHistoryUseCase;
        _openFileUseCase = openFileUseCase;
        _assignFileUseCase = assignFileUseCase;
        _renameFolderUseCase = renameFolderUseCase;
        _deleteFolderUseCase = deleteFolderUseCase;
    }

    partial void OnFolderIdChanged(string? value)
    {
        if (!string.IsNullOrEmpty(value))
            _ = LoadAsync();
    }

    public async Task LoadAsync(CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(FolderId)) return;

        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var folderId = Guid.Parse(FolderId);
            Files = await _getHistoryUseCase.ExecuteAsync(
                new GetHistoryQuery(FolderFilter: folderId), ct);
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
    private async Task AddFilesAsync(CancellationToken ct)
    {
        if (string.IsNullOrEmpty(FolderId)) return;

        try
        {
            var targetFolderId = Guid.Parse(FolderId);
            var all = await _getHistoryUseCase.ExecuteAsync(new GetHistoryQuery(), ct);

            // If a file is already in this folder, drop EVERY history entry
            // pointing at that path — including ones reopened later under a
            // different id — otherwise phantom duplicates show up in the picker.
            var pathsInFolder = all
                .Where(e => e.ProjectFolderId == targetFolderId)
                .Select(e => e.FilePath)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var available = all
                .Where(e => !pathsInFolder.Contains(e.FilePath))
                .Where(e => File.Exists(e.FilePath))
                .GroupBy(e => e.FilePath, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.OrderByDescending(e => e.OpenedAt).First())
                .OrderByDescending(e => e.OpenedAt)
                .ToArray();

            if (available.Length == 0)
            {
                await Shell.Current.DisplayAlertAsync(
                    AppResources.AddFiles,
                    AppResources.NoFilesAvailable,
                    AppResources.Confirm);
                return;
            }

            var labels = available
                .Select(e => $"{e.FileName}  •  {e.OpenedAt.LocalDateTime:dd.MM HH:mm}")
                .ToArray();

            var choice = await Shell.Current.DisplayActionSheetAsync(
                AppResources.ChooseFile,
                AppResources.Cancel,
                null,
                labels);

            if (string.IsNullOrEmpty(choice) || choice == AppResources.Cancel)
                return;

            int idx = Array.IndexOf(labels, choice);
            if (idx < 0) return;

            await _assignFileUseCase.ExecuteAsync(available[idx].Id, targetFolderId, ct);
            await LoadAsync(ct);
        }
        catch (InvalidOperationException)
        {
            ErrorMessage = AppResources.UnexpectedError;
        }
    }

    [RelayCommand]
    private async Task OpenFileAsync(HistoryEntry entry, CancellationToken ct)
    {
        if (!File.Exists(entry.FilePath)) return;

        BusyFileName = entry.FileName;
        IsOpeningFile = true;
        ErrorMessage = null;
        try
        {
            var filePath = FilePath.Create(entry.FilePath);
            var result = await _openFileUseCase.ExecuteAsync(new OpenFileRequest(filePath), ct);

            switch (result.RenderResult.Type)
            {
                case RenderType.Pdf:
                    await Shell.Current.GoToAsync("PdfViewer", new Dictionary<string, object>
                    {
                        { "PdfPath", result.RenderResult.PdfPath! },
                        { "Title", Path.GetFileNameWithoutExtension(entry.FileName) },
                        { "SourceFilePath", result.RenderResult.SourceFile.Value },
                        { "IsHtmlFile", result.FileType == FileType.Html },
                    });
                    break;
                case RenderType.WebView:
                    await Shell.Current.GoToAsync("DjvuViewer", new Dictionary<string, object>
                    {
                        { "SourceFilePath", result.RenderResult.SourceFile.Value },
                        { "Title", Path.GetFileNameWithoutExtension(entry.FileName) },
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
        catch (UnsupportedFileTypeException)
        {
            ErrorMessage = AppResources.UnsupportedFileType;
        }
        catch (FileConversionException)
        {
            ErrorMessage = AppResources.FileCorrupted;
        }
        catch (InvalidOperationException)
        {
            ErrorMessage = AppResources.UnexpectedError;
        }
        finally
        {
            IsOpeningFile = false;
            BusyFileName = null;
        }
    }

    [RelayCommand]
    private async Task RemoveFromFolderAsync(HistoryEntry entry, CancellationToken ct)
    {
        IsBusy = true;
        try
        {
            await _assignFileUseCase.ExecuteAsync(entry.Id, null, ct);
            await LoadAsync(ct);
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
    private async Task RenameAsync(CancellationToken ct)
    {
        if (string.IsNullOrEmpty(FolderId)) return;

        var newName = await Shell.Current.DisplayPromptAsync(
            AppResources.Rename,
            AppResources.FolderName,
            AppResources.Confirm,
            AppResources.Cancel,
            initialValue: FolderName);

        if (string.IsNullOrWhiteSpace(newName) || newName == FolderName) return;

        try
        {
            await _renameFolderUseCase.ExecuteAsync(Guid.Parse(FolderId), newName, ct);
            // Title binds to FolderName, so update it locally for an instant UI refresh.
            FolderName = newName.Trim();
        }
        catch (InvalidOperationException)
        {
            ErrorMessage = AppResources.UnexpectedError;
        }
    }

    [RelayCommand]
    private async Task DeleteAsync(CancellationToken ct)
    {
        if (string.IsNullOrEmpty(FolderId)) return;

        bool confirmed = await Shell.Current.DisplayAlertAsync(
            AppResources.Delete,
            AppResources.DeleteFolderConfirm,
            AppResources.Confirm,
            AppResources.Cancel);

        if (!confirmed) return;

        try
        {
            await _deleteFolderUseCase.ExecuteAsync(Guid.Parse(FolderId), ct);
            await Shell.Current.GoToAsync("..");
        }
        catch (InvalidOperationException)
        {
            ErrorMessage = AppResources.UnexpectedError;
        }
    }
}
