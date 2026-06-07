using Android.App;
using Android.Content.PM;
using Android.Content.Res;
using Android.OS;
using AndroidX.Core.View;

namespace UniViewer.Presentation;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        SetTheme(Resource.Style.UniViewerAppTheme);
        base.OnCreate(savedInstanceState);
        ApplySystemBarsContrast();
    }

    protected override void OnResume()
    {
        base.OnResume();
        ApplySystemBarsContrast();
    }

    public override void OnConfigurationChanged(Configuration newConfig)
    {
        base.OnConfigurationChanged(newConfig);
        ApplySystemBarsContrast();
    }

    private void ApplySystemBarsContrast()
    {
        if (Window?.DecorView is null)
            return;

        var nightMode = Resources?.Configuration?.UiMode & UiMode.NightMask;
        var isDark = nightMode == UiMode.NightYes;

        // Surface / SurfaceDark — kept in sync with Resources/Styles/Colors.xaml.
        var surface = isDark
            ? Android.Graphics.Color.ParseColor("#111318")
            : Android.Graphics.Color.ParseColor("#FAF9FD");

#pragma warning disable CA1422 // API 24+ baseline; the newer APIs only land in 30+.
        Window.SetStatusBarColor(surface);
        Window.SetNavigationBarColor(surface);
#pragma warning restore CA1422

        var controller = WindowCompat.GetInsetsController(Window, Window.DecorView);
        if (controller is null)
            return;

        controller.AppearanceLightStatusBars = !isDark;
        controller.AppearanceLightNavigationBars = !isDark;
    }
}
