using System.Diagnostics.CodeAnalysis;
using Microsoft.Maui.Controls;
using UniViewer.Presentation.ViewModels;

namespace UniViewer.Presentation.Views;

public partial class DjvuViewerPage : ContentPage
{
    private bool _bytesPushed;

    public DjvuViewerPage(DjvuViewerViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        InitializeComponent();
        BindingContext = viewModel;
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types",
        Justification = "Any failure pushing bytes to JS must be surfaced as a user-friendly error inside the WebView, not crash the page.")]
    private async void OnRawMessageReceived(object? sender, HybridWebViewRawMessageReceivedEventArgs e)
    {
        if (_bytesPushed) return;
        if (e?.Message != "ready") return;
        if (BindingContext is not DjvuViewerViewModel vm || string.IsNullOrEmpty(vm.SourceFilePath)) return;

        try
        {
            var bytes = await File.ReadAllBytesAsync(vm.SourceFilePath);
            var base64 = Convert.ToBase64String(bytes);
            _bytesPushed = true;
            // RawMessageReceived dispatches on a worker thread; Android WebView
            // mandates that all of its methods run on the main looper, so the
            // EvaluateJavaScriptAsync call must marshal back to the UI thread.
            await MainThread.InvokeOnMainThreadAsync(() =>
                WebView.EvaluateJavaScriptAsync($"loadDjVuFromBase64(\"{base64}\")"));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DjvuViewerPage: failed to push DjVu bytes: {ex}");
        }
    }
}
