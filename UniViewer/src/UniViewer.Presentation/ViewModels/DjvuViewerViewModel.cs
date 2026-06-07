using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace UniViewer.Presentation.ViewModels;

// Title is set before SourceFilePath so the page header is populated immediately.
[QueryProperty(nameof(NavTitle), "Title")]
[QueryProperty(nameof(SourceFilePath), "SourceFilePath")]
public sealed partial class DjvuViewerViewModel : ObservableObject
{
    [ObservableProperty]
    private string? _navTitle;

    [ObservableProperty]
    private string? _sourceFilePath;

    [ObservableProperty]
    private string _title = "";

    partial void OnNavTitleChanged(string? value)
    {
        if (!string.IsNullOrEmpty(value))
            Title = value;
    }

    [RelayCommand]
    private static async Task CloseAsync()
        => await Shell.Current.GoToAsync("..");
}
