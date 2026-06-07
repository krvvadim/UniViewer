using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UniViewer.Application.Services;
using UniViewer.Application.UseCases.GetHistory;
using UniViewer.Application.UseCases.OpenFile;
using UniViewer.Domain.Entities;
using UniViewer.Domain.Exceptions;
using UniViewer.Domain.ValueObjects;
using UniViewer.Presentation.Resources.Strings;
using OpenFileRequest = UniViewer.Application.UseCases.OpenFile.OpenFileRequest;

namespace UniViewer.Presentation.ViewModels;

public sealed partial class HomePageViewModel : ObservableObject
{
    private readonly IFilePickerService _picker;
    private readonly OpenFileUseCase _openFileUseCase;
    private readonly GetHistoryUseCase _getHistoryUseCase;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(PickFileCommand))]
    private bool _isBusy;

    [ObservableProperty]
    private bool _isOpeningFile;

    [ObservableProperty]
    private string? _busyFileName;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private IReadOnlyList<HistoryEntry> _recentFiles = [];

    public HomePageViewModel(
        IFilePickerService picker,
        OpenFileUseCase openFileUseCase,
        GetHistoryUseCase getHistoryUseCase)
    {
        _picker = picker;
        _openFileUseCase = openFileUseCase;
        _getHistoryUseCase = getHistoryUseCase;
    }

    public async Task LoadRecentFilesAsync(CancellationToken ct = default)
    {
        try
        {
            RecentFiles = await _getHistoryUseCase.ExecuteAsync(
                new GetHistoryQuery(HistoryFilter.AllTime), ct);
        }
        catch (OperationCanceledException) { }
        catch (SQLite.SQLiteException ex)
        {
            System.Diagnostics.Debug.WriteLine($"LoadRecentFiles SQLite error: {ex}");
            ErrorMessage = AppResources.UnexpectedError;
            RecentFiles = [];
        }
        catch (IOException ex)
        {
            System.Diagnostics.Debug.WriteLine($"LoadRecentFiles IO error: {ex}");
            ErrorMessage = AppResources.UnexpectedError;
            RecentFiles = [];
        }
        catch (InvalidOperationException ex)
        {
            System.Diagnostics.Debug.WriteLine($"LoadRecentFiles operation error: {ex}");
            ErrorMessage = AppResources.UnexpectedError;
            RecentFiles = [];
        }
    }

    [RelayCommand(CanExecute = nameof(CanPickFile))]
    private async Task PickFileAsync(CancellationToken ct)
    {
        ErrorMessage = null;
        try
        {
            var path = await _picker.PickAsync(ct);
            if (path is null) return;

            BusyFileName = Path.GetFileName(path.Value.Value);
            IsOpeningFile = true;
            IsBusy = true;
            var result = await _openFileUseCase.ExecuteAsync(new OpenFileRequest(path.Value), ct);
            await NavigateToResultAsync(result);
            await LoadRecentFilesAsync(ct);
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
        catch (InvalidOperationException)
        {
            ErrorMessage = AppResources.UnexpectedError;
        }
        finally
        {
            IsBusy = false;
            IsOpeningFile = false;
            BusyFileName = null;
        }
    }

    [RelayCommand]
    private async Task OpenRecentAsync(HistoryEntry entry, CancellationToken ct)
    {
        if (!File.Exists(entry.FilePath)) return;

        BusyFileName = entry.FileName;
        IsOpeningFile = true;
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var filePath = FilePath.Create(entry.FilePath);
            var result = await _openFileUseCase.ExecuteAsync(new OpenFileRequest(filePath), ct);
            await NavigateToResultAsync(result);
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
        catch (InvalidOperationException)
        {
            ErrorMessage = AppResources.UnexpectedError;
        }
        finally
        {
            IsBusy = false;
            IsOpeningFile = false;
            BusyFileName = null;
        }
    }

    private bool CanPickFile() => !IsBusy;

    private static async Task NavigateToResultAsync(OpenFileResult result)
    {
        switch (result.RenderResult.Type)
        {
            case RenderType.Pdf:
                await Shell.Current.GoToAsync("PdfViewer", new Dictionary<string, object>
                {
                    { "PdfPath", result.RenderResult.PdfPath! },
                    { "Title", Path.GetFileNameWithoutExtension(result.RenderResult.SourceFile.Value) },
                    { "SourceFilePath", result.RenderResult.SourceFile.Value },
                    { "IsHtmlFile", result.FileType == FileType.Html },
                });
                break;
            case RenderType.WebView:
                await Shell.Current.GoToAsync("DjvuViewer", new Dictionary<string, object>
                {
                    { "SourceFilePath", result.RenderResult.SourceFile.Value },
                    { "Title", Path.GetFileNameWithoutExtension(result.RenderResult.SourceFile.Value) },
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
}
