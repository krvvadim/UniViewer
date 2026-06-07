namespace UniViewer.Presentation;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("PdfViewer", typeof(Views.PdfViewerPage));
        Routing.RegisterRoute("DjvuViewer", typeof(Views.DjvuViewerPage));
        Routing.RegisterRoute("ArchiveBrowser", typeof(Views.ArchiveBrowserPage));
        Routing.RegisterRoute("FolderDetail", typeof(Views.FolderDetailPage));
    }
}
