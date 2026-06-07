using UniViewer.Presentation.ViewModels;

namespace UniViewer.Presentation.Views;

public partial class ArchiveBrowserPage : ContentPage
{
    public ArchiveBrowserPage(ArchiveBrowserViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
