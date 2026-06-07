using Microsoft.Extensions.DependencyInjection;
using UniViewer.Application.Services;
using UniViewer.Domain.Interfaces;
using UniViewer.Infrastructure.Archives;
using UniViewer.Infrastructure.FileHandlers;
using UniViewer.Infrastructure.FileTypeDetection;
using UniViewer.Infrastructure.Persistence;

namespace UniViewer.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string databasePath)
    {
        ArgumentNullException.ThrowIfNull(databasePath);

        services.AddSingleton(_ => new UniViewerDbContext(databasePath));
        services.AddScoped<IHistoryRepository, HistoryRepository>();
        services.AddScoped<IProjectFolderRepository, ProjectFolderRepository>();
        services.AddScoped<IConversionCacheRepository, ConversionCacheRepository>();

        services.AddSingleton<IFileTypeDetector, HybridFileTypeDetector>();

        services.AddScoped<DocxHandler>();
        services.AddScoped<XlsxHandler>();
        services.AddScoped<PptxHandler>();
        services.AddScoped<CsvHandler>();
        services.AddScoped<RtfHandler>();
        services.AddScoped<ImageHandler>();
        services.AddScoped<TrueTypeFontHandler>();
        services.AddSingleton<DjvuHandler>();
        services.AddScoped<PlainTextHandler>();
        services.AddScoped<SourceCodeHandler>();
        services.AddScoped<HtmlHandler>();
        services.AddSingleton<PdfPassthroughHandler>();
        services.AddSingleton<ZipArchiveHandler>();
        services.AddSingleton<RarArchiveHandler>();
        services.AddScoped<IFileHandlerRouter, FileHandlerRouter>();

        services.AddSingleton<IArchiveBrowser, SharpCompressArchiveBrowser>();
        services.AddSingleton<IArchiveEntryExtractor, SharpCompressArchiveEntryExtractor>();

        return services;
    }
}
