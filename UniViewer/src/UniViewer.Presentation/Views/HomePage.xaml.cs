using System.Diagnostics.CodeAnalysis;
using UniViewer.Presentation.ViewModels;

namespace UniViewer.Presentation.Views;

public partial class HomePage : ContentPage
{
    private readonly HomePageViewModel _viewModel;

    public HomePage(HomePageViewModel viewModel)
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
            await _viewModel.LoadRecentFilesAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"HomePage.OnAppearing failed: {ex}");
        }
    }
}
