using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UniViewer.Application.UseCases.GetHistory;
using UniViewer.Application.UseCases.ManageProjectFolders;
using UniViewer.Application.UseCases.OpenFile;
using UniViewer.Application.UseCases.ToggleFavorite;
using UniViewer.Domain.Entities;
using UniViewer.Domain.Exceptions;
using UniViewer.Domain.Interfaces;
using UniViewer.Domain.ValueObjects;
using UniViewer.Presentation.Resources.Strings;
using OpenFileRequest = UniViewer.Application.UseCases.OpenFile.OpenFileRequest;

namespace UniViewer.Presentation.ViewModels;

public sealed record FilterOption(HistoryFilter Value, string DisplayName);

public sealed record CategoryOption(FileTypeCategory Value, string DisplayName);

public sealed partial class HistoryViewModel : ObservableObject
{
    private readonly GetHistoryUseCase _getHistoryUseCase;
    private readonly OpenFileUseCase _openFileUseCase;
    private readonly ToggleFavoriteUseCase _toggleFavoriteUseCase;
    private readonly AssignFileToFolderUseCase _assignFileUseCase;
    private readonly IProjectFolderRepository _folderRepository;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private bool _isOpeningFile;

    [ObservableProperty]
    private string? _busyFileName;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private IReadOnlyList<HistoryEntry> _entries = [];

    [ObservableProperty]
    private FilterOption _selectedFilter;

    [ObservableProperty]
    private CategoryOption _selectedCategory;

    [ObservableProperty]
    private string _searchText = "";

    public IReadOnlyList<FilterOption> FilterOptions { get; }

    public IReadOnlyList<CategoryOption> CategoryOptions { get; }

    public HistoryViewModel(
        GetHistoryUseCase getHistoryUseCase,
        OpenFileUseCase openFileUseCase,
        ToggleFavoriteUseCase toggleFavoriteUseCase,
        AssignFileToFolderUseCase assignFileUseCase,
        IProjectFolderRepository folderRepository)
    {
        _getHistoryUseCase = getHistoryUseCase;
        _openFileUseCase = openFileUseCase;
        _toggleFavoriteUseCase = toggleFavoriteUseCase;
        _assignFileUseCase = assignFileUseCase;
        _folderRepository = folderRepository;

        FilterOptions =
        [
            new FilterOption(HistoryFilter.AllTime, AppResources.AllTime),
            new FilterOption(HistoryFilter.Today, AppResources.Today),
            new FilterOption(HistoryFilter.Week, AppResources.ThisWeek),
            new FilterOption(HistoryFilter.Month, AppResources.ThisMonth),
        ];
        _selectedFilter = FilterOptions[0];

        CategoryOptions =
        [
            new CategoryOption(FileTypeCategory.All,           AppResources.CategoryAll),
            new CategoryOption(FileTypeCategory.Documents,     AppResources.CategoryDocuments),
            new CategoryOption(FileTypeCategory.Spreadsheets,  AppResources.CategorySpreadsheets),
            new CategoryOption(FileTypeCategory.Presentations, AppResources.CategoryPresentations),
            new CategoryOption(FileTypeCategory.TextAndCode,   AppResources.CategoryTextAndCode),
            new CategoryOption(FileTypeCategory.Images,        AppResources.CategoryImages),
            new CategoryOption(FileTypeCategory.Fonts,         AppResources.CategoryFonts),
            new CategoryOption(FileTypeCategory.Archives,      AppResources.CategoryArchives),
        ];
        _selectedCategory = CategoryOptions[0];
    }

    partial void OnSelectedFilterChanged(FilterOption value) => _ = LoadAsync();

    partial void OnSelectedCategoryChanged(CategoryOption value) => _ = LoadAsync();

    partial void OnSearchTextChanged(string value) => _ = LoadAsync();

    public async Task LoadAsync(CancellationToken ct = default)
    {
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            Entries = await _getHistoryUseCase.ExecuteAsync(
                new GetHistoryQuery(
                    SelectedFilter.Value,
                    CategoryFilter: SelectedCategory.Value,
                    SearchText: SearchText), ct);
        }
        catch (OperationCanceledException) { }
        catch (SQLite.SQLiteException ex)
        {
            System.Diagnostics.Debug.WriteLine($"History SQLite error: {ex}");
            ErrorMessage = AppResources.UnexpectedError;
            Entries = [];
        }
        catch (IOException ex)
        {
            System.Diagnostics.Debug.WriteLine($"History IO error: {ex}");
            ErrorMessage = AppResources.UnexpectedError;
            Entries = [];
        }
        catch (InvalidOperationException ex)
        {
            System.Diagnostics.Debug.WriteLine($"History operation error: {ex}");
            ErrorMessage = AppResources.UnexpectedError;
            Entries = [];
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task OpenEntryAsync(HistoryEntry entry, CancellationToken ct)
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
    private async Task ToggleFavoriteAsync(HistoryEntry entry, CancellationToken ct)
    {
        try
        {
            await _toggleFavoriteUseCase.ExecuteAsync(entry.Id, ct);
            await LoadAsync(ct);
        }
        catch (InvalidOperationException)
        {
            ErrorMessage = AppResources.UnexpectedError;
        }
    }

    [RelayCommand]
    private async Task AssignToFolderAsync(HistoryEntry entry, CancellationToken ct)
    {
        try
        {
            var folders = await _folderRepository.GetAllAsync(ct);

            if (folders.Count == 0)
            {
                await Shell.Current.DisplayAlertAsync(
                    AppResources.MoveToFolder,
                    AppResources.NoFoldersExistHint,
                    AppResources.Confirm);
                return;
            }

            var noFolderLabel = AppResources.NoFolder;
            var folderNames = folders.Select(f => f.Name).ToArray();
            // "No folder" option lets the user clear an existing assignment
            // without having to open a specific folder first.
            var options = folderNames.Append(noFolderLabel).ToArray();

            var choice = await Shell.Current.DisplayActionSheetAsync(
                AppResources.ChooseFolder,
                AppResources.Cancel,
                null,
                options);

            if (string.IsNullOrEmpty(choice) || choice == AppResources.Cancel)
                return;

            Guid? targetId = choice == noFolderLabel
                ? null
                : folders.FirstOrDefault(f => f.Name == choice)?.Id;

            await _assignFileUseCase.ExecuteAsync(entry.Id, targetId, ct);
            await LoadAsync(ct);
        }
        catch (InvalidOperationException)
        {
            ErrorMessage = AppResources.UnexpectedError;
        }
    }
}
