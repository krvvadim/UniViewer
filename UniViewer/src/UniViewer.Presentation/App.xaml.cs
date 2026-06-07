using System.Diagnostics.CodeAnalysis;
using Microsoft.Maui.Controls;
using UniViewer.Infrastructure.Persistence;
using UniViewer.Presentation.Services;

namespace UniViewer.Presentation;

[SuppressMessage("Naming", "CA1724:Type names should not match namespaces", Justification = "Android.App namespace is system-defined and unavoidable in MAUI")]
public partial class App : Microsoft.Maui.Controls.Application
{
    private readonly UniViewerDbContext _dbContext;

    public App(UniViewerDbContext dbContext, ILocalizationService localizationService)
    {
        ArgumentNullException.ThrowIfNull(localizationService);
        localizationService.Apply();
        InitializeComponent();
        ApplySavedTheme();
        _dbContext = dbContext;
    }

    private void ApplySavedTheme()
    {
        var theme = Preferences.Default.Get("AppTheme", "System");
        UserAppTheme = theme switch
        {
            "Light" => AppTheme.Light,
            "Dark" => AppTheme.Dark,
            _ => AppTheme.Unspecified,
        };
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types",
        Justification = "async void OnStart: any unhandled exception terminates the Android process; DB initialisation must not block startup.")]
    protected override async void OnStart()
    {
        base.OnStart();
        try
        {
            await _dbContext.InitializeAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB initialization failed: {ex}");
        }
    }
}
