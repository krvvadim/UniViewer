using System.ComponentModel;
using UniViewer.Presentation.ViewModels;

namespace UniViewer.Presentation.Views;

public partial class PdfViewerPage : ContentPage
{
    private readonly ToolbarItem _htmlToggleItem;

    public PdfViewerPage(PdfViewerViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        InitializeComponent();
        BindingContext = viewModel;

        // The HTML toggle is only meaningful for HTML files, so we add it on
        // demand instead of carrying a permanently-disabled item in the bar.
        _htmlToggleItem = new ToolbarItem
        {
            Order = ToolbarItemOrder.Secondary,
            Command = new Command(async () =>
            {
                if (BindingContext is PdfViewerViewModel vm && vm.ToggleHtmlViewCommand.CanExecute(null))
                    await vm.ToggleHtmlViewCommand.ExecuteAsync(null);
            }),
        };
        _htmlToggleItem.SetBinding(MenuItem.TextProperty, new Binding(nameof(PdfViewerViewModel.HtmlToggleLabel)));

        viewModel.PropertyChanged += OnViewModelPropertyChanged;
        SyncHtmlToggleVisibility(viewModel.IsHtmlFile);
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PdfViewerViewModel.IsHtmlFile)
            && BindingContext is PdfViewerViewModel vm)
        {
            SyncHtmlToggleVisibility(vm.IsHtmlFile);
        }
    }

    private void SyncHtmlToggleVisibility(bool show)
    {
        var present = ToolbarItems.Contains(_htmlToggleItem);
        if (show && !present)
            ToolbarItems.Insert(0, _htmlToggleItem);
        else if (!show && present)
            ToolbarItems.Remove(_htmlToggleItem);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (BindingContext is PdfViewerViewModel vm)
        {
            vm.PropertyChanged -= OnViewModelPropertyChanged;
            vm.Dispose();
        }
    }
}
