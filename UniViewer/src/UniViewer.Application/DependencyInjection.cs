using Microsoft.Extensions.DependencyInjection;
using UniViewer.Application.Services;
using UniViewer.Application.UseCases.BrowseArchive;
using UniViewer.Application.UseCases.GetHistory;
using UniViewer.Application.UseCases.ManageProjectFolders;
using UniViewer.Application.UseCases.OpenArchiveEntry;
using UniViewer.Application.UseCases.OpenFile;
using UniViewer.Application.UseCases.ToggleFavorite;

namespace UniViewer.Application;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<OpenFileUseCase>();
        services.AddScoped<GetHistoryUseCase>();
        services.AddScoped<CreateFolderUseCase>();
        services.AddScoped<RenameFolderUseCase>();
        services.AddScoped<DeleteFolderUseCase>();
        services.AddScoped<AssignFileToFolderUseCase>();
        services.AddScoped<ToggleFavoriteUseCase>();
        services.AddScoped<BrowseArchiveUseCase>();
        services.AddScoped<OpenArchiveEntryUseCase>();
        return services;
    }
}
