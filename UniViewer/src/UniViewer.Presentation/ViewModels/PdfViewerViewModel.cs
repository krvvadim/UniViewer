using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UniViewer.Application.UseCases.OpenFile;
using UniViewer.Domain.Exceptions;
using UniViewer.Domain.ValueObjects;
using UniViewer.Presentation.Resources.Strings;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using OpenFileRequest = UniViewer.Application.UseCases.OpenFile.OpenFileRequest;

namespace UniViewer.Presentation.ViewModels;

// NavTitle is declared first so Shell sets it before PdfPath:
// OnPdfPathChanged kicks off LoadAsync, which reads NavTitle synchronously.
[QueryProperty(nameof(NavTitle), "Title")]
[QueryProperty(nameof(SourceFilePath), "SourceFilePath")]
[QueryProperty(nameof(IsHtmlFile), "IsHtmlFile")]
[QueryProperty(nameof(PdfPath), "PdfPath")]
public sealed partial class PdfViewerViewModel : ObservableObject, IDisposable
{
    private readonly OpenFileUseCase _openFileUseCase;

    [ObservableProperty]
    private string? _pdfPath;

    [ObservableProperty]
    private string? _navTitle;

    [ObservableProperty]
    private string? _sourceFilePath;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HtmlToggleLabel))]
    private bool _isHtmlFile;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HtmlToggleLabel))]
    private bool _renderHtmlAsPage;

    [ObservableProperty]
    private Stream? _documentSource;

    [ObservableProperty]
    private string _title = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ToggleHtmlViewCommand))]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    public PdfViewerViewModel(OpenFileUseCase openFileUseCase)
    {
        _openFileUseCase = openFileUseCase;
    }

    public string HtmlToggleLabel => RenderHtmlAsPage
        ? AppResources.ViewHtmlAsCode
        : AppResources.ViewHtmlAsPage;

    partial void OnPdfPathChanged(string? value)
    {
        if (!string.IsNullOrEmpty(value))
            _ = LoadAsync(value);
    }

    private async Task LoadAsync(string path)
    {
        IsBusy = true;
        DisposeStream();
        try
        {
            Title = !string.IsNullOrEmpty(NavTitle)
                ? NavTitle
                : Path.GetFileNameWithoutExtension(path);
            DocumentSource = await Task.Run(() => File.OpenRead(path));
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanToggleHtmlView))]
    private async Task ToggleHtmlViewAsync(CancellationToken ct)
    {
        if (string.IsNullOrEmpty(SourceFilePath))
            return;

        ErrorMessage = null;
        IsBusy = true;
        try
        {
            var nextMode = !RenderHtmlAsPage;
            var filePath = FilePath.Create(SourceFilePath);
            var result = await _openFileUseCase.ExecuteAsync(
                new OpenFileRequest(filePath, RenderHtmlAsPage: nextMode),
                ct);

            if (result.RenderResult.Type != RenderType.Pdf || result.RenderResult.PdfPath is null)
                return;

            RenderHtmlAsPage = nextMode;
            // Setting PdfPath triggers OnPdfPathChanged → LoadAsync.
            PdfPath = result.RenderResult.PdfPath;
        }
        catch (OperationCanceledException) { }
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
        }
    }

    [RelayCommand]
    private async Task ShareAsync()
    {
        if (string.IsNullOrWhiteSpace(PdfPath))
            return;

        if (!File.Exists(PdfPath))
            return;

        await Share.Default.RequestAsync(
            new ShareFileRequest
            {
                Title = Path.GetFileName(PdfPath),
                File = new ShareFile(PdfPath)
            });
    }

    private bool CanToggleHtmlView() => IsHtmlFile && !IsBusy && !string.IsNullOrEmpty(SourceFilePath);

    [RelayCommand]
    private static async Task CloseAsync()
        => await Shell.Current.GoToAsync("..");

    public void Dispose() => DisposeStream();

    private void DisposeStream()
    {
        DocumentSource?.Dispose();
        DocumentSource = null;
    }
}
