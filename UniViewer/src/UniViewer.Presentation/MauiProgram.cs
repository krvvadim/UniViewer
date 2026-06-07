using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Core.Hosting;
using UniViewer.Application;
using UniViewer.Infrastructure;
using UniViewer.Infrastructure.FileTypeDetection;

namespace UniViewer.Presentation;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        TryRegisterSyncfusionLicense();
        StartFileDetectionWarmup();

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureSyncfusionCore()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("Roboto-Regular.ttf", "Roboto");
                fonts.AddFont("JetBrainsMono-Regular.ttf", "JetBrainsMono");
                fonts.AddFont("MaterialIconsOutlined.otf", "MaterialIcons");
            });

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "uniViewer.db");
        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(dbPath);
        builder.Services.AddPresentation();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types",
        Justification = "Warmup is a best-effort background job; failures here are non-fatal and will surface on the first real detection call.")]
    private static void StartFileDetectionWarmup()
    {
        _ = Task.Run(() =>
        {
            try { MagicBytesDetector.Warmup(); }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"MimeDetective warmup failed: {ex}");
            }
        });
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types",
        Justification = "License registration must not abort startup; any failure here is non-critical.")]
    private static void TryRegisterSyncfusionLicense()
    {
        try
        {
            using var stream = FileSystem.OpenAppPackageFileAsync("syncfusion.license.txt")
                .GetAwaiter().GetResult();
            using var reader = new StreamReader(stream);
            var key = reader.ReadToEnd().Trim();
            if (!string.IsNullOrEmpty(key))
                Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(key);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Syncfusion license registration skipped: {ex}");
        }
    }
}
