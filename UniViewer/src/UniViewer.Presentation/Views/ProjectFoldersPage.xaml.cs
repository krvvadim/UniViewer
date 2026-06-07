using System.Diagnostics.CodeAnalysis;
using UniViewer.Presentation.ViewModels;

namespace UniViewer.Presentation.Views;

public partial class ProjectFoldersPage : ContentPage
{
    private readonly ProjectFoldersViewModel _viewModel;

    public ProjectFoldersPage(ProjectFoldersViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types",
        Justification = "Safety net for async void: any unhandled exception terminates the Android process.")]
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            await _viewModel.LoadAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"ProjectFoldersPage.OnAppearing failed: {ex}");
        }
    }
}
