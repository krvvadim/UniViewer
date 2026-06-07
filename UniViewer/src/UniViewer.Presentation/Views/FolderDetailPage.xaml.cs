using UniViewer.Presentation.ViewModels;

namespace UniViewer.Presentation.Views;

public partial class FolderDetailPage : ContentPage
{
    public FolderDetailPage(FolderDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
