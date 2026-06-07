using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UniViewer.Application.UseCases.ManageProjectFolders;
using UniViewer.Domain.Entities;
using UniViewer.Domain.Interfaces;
using UniViewer.Presentation.Resources.Strings;

namespace UniViewer.Presentation.ViewModels;

public sealed partial class ProjectFoldersViewModel : ObservableObject
{
    private readonly IProjectFolderRepository _repository;
    private readonly CreateFolderUseCase _createFolderUseCase;
    private readonly DeleteFolderUseCase _deleteFolderUseCase;
    private readonly RenameFolderUseCase _renameFolderUseCase;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private IReadOnlyList<ProjectFolder> _folders = [];

    public ProjectFoldersViewModel(
        IProjectFolderRepository repository,
        CreateFolderUseCase createFolderUseCase,
        DeleteFolderUseCase deleteFolderUseCase,
        RenameFolderUseCase renameFolderUseCase)
    {
        _repository = repository;
        _createFolderUseCase = createFolderUseCase;
        _deleteFolderUseCase = deleteFolderUseCase;
        _renameFolderUseCase = renameFolderUseCase;
    }

    public async Task LoadAsync(CancellationToken ct = default)
    {
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            Folders = await _repository.GetAllAsync(ct);
        }
        catch (OperationCanceledException) { }
        catch (SQLite.SQLiteException ex)
        {
            System.Diagnostics.Debug.WriteLine($"Folders SQLite error: {ex}");
            ErrorMessage = AppResources.UnexpectedError;
            Folders = [];
        }
        catch (IOException ex)
        {
            System.Diagnostics.Debug.WriteLine($"Folders IO error: {ex}");
            ErrorMessage = AppResources.UnexpectedError;
            Folders = [];
        }
        catch (InvalidOperationException ex)
        {
            System.Diagnostics.Debug.WriteLine($"Folders operation error: {ex}");
            ErrorMessage = AppResources.UnexpectedError;
            Folders = [];
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private static async Task OpenFolderAsync(ProjectFolder folder)
    {
        await Shell.Current.GoToAsync("FolderDetail", new Dictionary<string, object>
        {
            { "FolderId", folder.Id.ToString() },
            { "FolderName", folder.Name },
        });
    }

    [RelayCommand]
    private async Task CreateFolderAsync(CancellationToken ct)
    {
        var name = await Shell.Current.DisplayPromptAsync(
            AppResources.NewFolder,
            AppResources.EnterFolderName,
            AppResources.Confirm,
            AppResources.Cancel);

        if (string.IsNullOrWhiteSpace(name)) return;

        IsBusy = true;
        try
        {
            await _createFolderUseCase.ExecuteAsync(name, "#0066CC", ct);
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
    private async Task DeleteFolderAsync(ProjectFolder folder, CancellationToken ct)
    {
        bool confirmed = await Shell.Current.DisplayAlertAsync(
            AppResources.Delete,
            $"{folder.Name}?",
            AppResources.Confirm,
            AppResources.Cancel);

        if (!confirmed) return;

        IsBusy = true;
        try
        {
            await _deleteFolderUseCase.ExecuteAsync(folder.Id, ct);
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
    private async Task RenameFolderAsync(ProjectFolder folder, CancellationToken ct)
    {
        var name = await Shell.Current.DisplayPromptAsync(
            AppResources.Rename,
            AppResources.FolderName,
            AppResources.Confirm,
            AppResources.Cancel,
            initialValue: folder.Name);

        if (string.IsNullOrWhiteSpace(name)) return;

        IsBusy = true;
        try
        {
            await _renameFolderUseCase.ExecuteAsync(folder.Id, name, ct);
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
}
