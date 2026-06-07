using Microsoft.Extensions.DependencyInjection;
using UniViewer.Application.Services;
using UniViewer.Presentation.Services;
using UniViewer.Presentation.ViewModels;
using UniViewer.Presentation.Views;

namespace UniViewer.Presentation;

public static class PresentationServiceCollectionExtensions
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddSingleton<IFilePickerService, FilePickerService>();
        services.AddSingleton<ILocalizationService, LocalizationService>();
        services.AddSingleton<IEmbeddedFontProvider, MauiEmbeddedFontProvider>();

        // ViewModels
        services.AddTransient<HomePageViewModel>();
        services.AddTransient<HistoryViewModel>();
        services.AddTransient<PdfViewerViewModel>();
        services.AddTransient<DjvuViewerViewModel>();
        services.AddTransient<ArchiveBrowserViewModel>();
        services.AddTransient<ProjectFoldersViewModel>();
        services.AddTransient<FolderDetailViewModel>();
        services.AddTransient<SettingsViewModel>();

        // Pages
        services.AddTransient<HomePage>();
        services.AddTransient<HistoryPage>();
        services.AddTransient<PdfViewerPage>();
        services.AddTransient<DjvuViewerPage>();
        services.AddTransient<ArchiveBrowserPage>();
        services.AddTransient<ProjectFoldersPage>();
        services.AddTransient<FolderDetailPage>();
        services.AddTransient<SettingsPage>();

        return services;
    }
}
